import { Component } from '@angular/core';

@Component({
  selector: 'app-page-not-found',
  templateUrl: './page-not-found.component.html',
  styles: [`
    .page-not-found-container {
      display: flex;
      justify-content: center;
      align-items: center;
      height: 80vh;
      padding: 1rem;
    }

    .page-not-found-card {
      text-align: center;
      max-width: 400px;
      padding: 2rem;
      border: 1px solid #e0e0e0;
      border-radius: 8px;
      box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
    }

    .error-code {
      font-size: 4rem;
      margin: 0;
    }

    .error-title {
      font-size: 1.75rem;
      margin: 0.5rem 0;
    }

    .error-message {
      margin: 1rem 0 1.5rem;
      color: #666;
    }  
  `]
})
export class PageNotFoundComponent {

}
