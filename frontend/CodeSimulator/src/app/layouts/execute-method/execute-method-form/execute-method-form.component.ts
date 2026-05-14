import { Component } from '@angular/core';
import DropdownOption from '../../../components/dropdown/models/DropdownOption';
import { FormArray, FormControl, FormGroup, Validators } from '@angular/forms';
import { ClassService } from '../../../../backend/services/class/class.service';
import { ExecuteMethodService } from '../../../../backend/services/execute/execute-method.service';
import { GetAllMethodsImplementationsResponseModel } from '../../../../backend/services/class/models/GetAllMethodsImplementationsResponseModel';
import { ExecuteMethodModel } from '../../../../backend/services/execute/models/ExecuteMethodModel';
import { HttpResponse } from '@angular/common/http';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';

@Component({
  selector: 'app-execute-method-form',
  templateUrl: './execute-method-form.component.html',
  styles: [`
    .trace-box {
      display: inline-block;
      width: fit-content;
      max-width: 90vw;
      max-height: 70vh;
      white-space: pre;
      overflow: auto;
      text-align: left;
      font-family: monospace;
      background-color: inherit;
      color: #fff;
      border: 1px solid #444;
      border-radius: 0.5rem;
      padding: 1rem;
    }
  `]
})
export class ExecuteMethodFormComponent {
  loadOptions: DropdownOption[] = [];
  isLoadingClasses = true;

  private referenceMethodOptions: GetAllMethodsImplementationsResponseModel[] = [];
  private objectMethodOptions: GetAllMethodsImplementationsResponseModel[] = [];
  methodOptions: GetAllMethodsImplementationsResponseModel[] = [];
  isLoadingMethods = false;

  pluginOptions: DropdownOption[] = [];
  isLoadingPlugins = false;

  resultImageUrl?: string;
  resultHtml?: SafeHtml;
  resultText?: string;

  readonly formField = {
    referenceTypeId: { 
      name: 'referenceTypeId',
      required: 'Referece class is required' 
    },
    objectTypeId: {
      name: 'objectTypeId',
      required: 'Object class is required'
    },
    methodId: { 
      name: 'methodId',
      required: 'Select method' 
    },
    pluginName: {
      name: 'pluginName'
    }
  };

  readonly executeMethodForm = new FormGroup({
    [this.formField.referenceTypeId.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.objectTypeId.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.methodId.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.pluginName.name]: new FormControl<string>('', {
      validators: []
    }),
      ParameterInstances: new FormArray<FormControl<string | null>>([])
  });

  executeStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _classService: ClassService,
    private readonly _executeService: ExecuteMethodService,
    private readonly _sanitizer: DomSanitizer
  ) {}

  ngOnInit() {
    this.loadClassOptions();
    this.subscribeToReferenceTypeChanges();
    this.subscribeToObjectTypeChanges();

    this.executeMethodForm
      .get(this.formField.methodId.name)!
      .valueChanges
      .subscribe(() => this.buildParameterControls());
  }

  public loadPluginOptions() {
    this.isLoadingPlugins = true;
    this._executeService.getAvailablePlugins().subscribe({
      next: (dtos) => {
        this.pluginOptions = dtos.map(p => ({
          label: `${p.name} (${p.contentType})`,
          value: p.name
        }));
        this.isLoadingPlugins = false;
      },
      error: (err) => {
        console.error('Error loading plugins', err);
        this.pluginOptions = [];
        this.isLoadingPlugins = false;
      }
    });
  }

  private subscribeToReferenceTypeChanges(): void {
    this.executeMethodForm
      .get(this.formField.referenceTypeId.name)!
      .valueChanges
      .subscribe(classId => {
        if (classId) {
          this.fetchReferenceMethods(classId);
        } else {
          this.clearReferenceMethods();
        }
      });
  }

  private subscribeToObjectTypeChanges(): void {
    this.executeMethodForm
      .get(this.formField.objectTypeId.name)!
      .valueChanges
      .subscribe(classId => {
        if (classId) {
          this.fetchObjectMethods(classId);
        } else {
          this.clearObjectMethods();
        }
      });
  }

  private fetchReferenceMethods(classId: string): void {
    this.isLoadingMethods = true;
    this._classService.getClassMethodsImplementations(classId).subscribe({
      next: sigs => {
        this.referenceMethodOptions = sigs;
        this.updateCombinedMethods();
        this.isLoadingMethods = false;
      },
      error: () => {
        this.referenceMethodOptions = [];
        this.updateCombinedMethods();
        this.isLoadingMethods = false;
      }
    });
  }

  private clearReferenceMethods(): void {
    this.referenceMethodOptions = [];
    this.updateCombinedMethods();
  }

  private clearObjectMethods(): void {
    this.objectMethodOptions = [];
    this.updateCombinedMethods();
  }

  private updateCombinedMethods(): void {
    const all = [
      ...this.referenceMethodOptions,
      ...this.objectMethodOptions
    ];

    const uniqueMap = new Map<string, GetAllMethodsImplementationsResponseModel>();
    for (const m of all) {
      uniqueMap.set(m.methodImplementationId, m);
    }

    this.methodOptions = Array.from(uniqueMap.values());
    this.buildParameterControls();
  }

  private fetchObjectMethods(classId: string): void {
    this.isLoadingMethods = true;
    this._classService.getClassMethodsImplementations(classId).subscribe({
      next: sigs => {
        this.objectMethodOptions = sigs;
        this.updateCombinedMethods();
        this.isLoadingMethods = false;
      },
      error: () => {
        this.objectMethodOptions = [];
        this.updateCombinedMethods();
        this.isLoadingMethods = false;
      }
    });
  }

  private loadClassOptions() {
    this.isLoadingClasses = true;

    this._classService.getAllClasses().subscribe({
      next: (classes) => {
        this.loadOptions = classes.map(c => ({
          label: c.name,
          value: c.id
        }));
        this.isLoadingClasses = false;
      },
      error: (error) => {
        console.error('Error loading classes:', error);
        this.loadOptions = [];
        this.isLoadingClasses = false;
      }
    });
  }

  private buildParameterControls(): void {
    const array = this.executeMethodForm.get('ParameterInstances') as FormArray;
    array.clear();

    const methodId = this.executeMethodForm.get('methodId')!.value;
    const method = this.methodOptions.find(m => m.methodImplementationId === methodId);
    if (!method?.parameters) {
      return;
    }

    for (let _ of method.parameters) {
      array.push(new FormControl<string | null>(null));
    }
  }

  public onSubmit(): void {
    if (this.executeMethodForm.invalid) {
      this.executeMethodForm.markAllAsTouched();
      return;
    }

    const raw = this.executeMethodForm.value as {
      referenceTypeId: string;
      objectTypeId: string;
      methodId: string;
      pluginName: string;
      ParameterInstances?: (string | null)[];
    };

    const selected = this.methodOptions.find(
      m => m.methodImplementationId === raw.methodId
    );

    const parameterInstances = (selected?.parameters ?? [])
    .map((p, i) => {
      const pickedId = raw.ParameterInstances?.[i];
      if (!pickedId) {
        return null;
      }
      const opt = this.loadOptions.find(o => o.value === pickedId);
      return {
        ParameterId: p.id,
        InstantiatedTypeName: opt?.label ?? ''
      } as { ParameterId: string; InstantiatedTypeName: string };
    })
    .filter((x): x is { ParameterId: string; InstantiatedTypeName: string } => x !== null);

    const values: ExecuteMethodModel = {
      ReferenceTypeId: raw.referenceTypeId,
      ObjectTypeId: raw.objectTypeId,
      MethodId: raw.methodId,
      PluginName: raw.pluginName ?? '',
      ParameterInstances: parameterInstances
    };

    this.executeStatus = { loading: true };
    this.resultImageUrl = this.resultHtml = this.resultText = undefined;

    this._executeService.executeMethod(values)
    .subscribe({
      next: (resp: HttpResponse<Blob>) => {
        this.executeStatus = null;
        const ct = resp.headers.get('content-type') || '';

        if (ct.startsWith('image/')) {
          this.resultImageUrl = URL.createObjectURL(resp.body!);

        } else if (ct.includes('html')) {
          resp.body!.text().then(html => {
            this.resultHtml = this._sanitizer.bypassSecurityTrustHtml(html);
          });

        } else {
          resp.body!.text().then(txt => {
            this.resultText = txt;
          });
        }
      },
      error: err => {
        this.executeStatus = {};

        if (err instanceof Blob) {
          err.text().then((text: string) => {
            let msg = text;
            try {
              const obj = JSON.parse(text);
              msg = obj.message ?? JSON.stringify(obj);
            } catch {
            }
            this.executeStatus = { error: msg };
          });
        } else {
          const fallback =
            typeof err === 'string'
              ? err
              : err?.message ?? err.message ?? 'Error desconocido';
          this.executeStatus = { error: fallback };
        }
      }
    });
  }

  get currentParameters(): GetAllMethodsImplementationsResponseModel['parameters'] {
    const methodId = this.executeMethodForm.get('methodId')?.value;
    const method = this.methodOptions.find(m => m.methodImplementationId === methodId);
    return method?.parameters || [];
  }

  get parameterInstancesFormArray(): FormArray {
    return this.executeMethodForm.get('ParameterInstances') as FormArray;
  }
}
