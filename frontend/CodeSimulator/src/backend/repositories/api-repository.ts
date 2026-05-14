import {
    HttpClient,
    HttpErrorResponse,
    HttpHeaders,
    HttpResponse,
  } from '@angular/common/http';
  import { Observable, catchError, retry, throwError } from 'rxjs';
import environments from '../../app/environments';
  
export default abstract class ApiRepository {
  protected get fullEndpoint(): string {
      return this._apiOrigin;
  }

  protected get headers() {
    return {
      headers: new HttpHeaders({
        accept: 'application/json',
        Authorization: environments.apiKey,
      }),
    };
  }
  
  constructor(
    protected readonly _apiOrigin: string,
    protected readonly _http: HttpClient
  ) {}

  protected get<T>(extraResource = '', query = ''): Observable<T> {
    query = query ? `?${query}` : '';
    extraResource = extraResource ? `/${extraResource}` : '';

    return this._http
      .get<T>(`${this.fullEndpoint}${extraResource}${query}`, this.headers)
      .pipe(retry(3), catchError(this.handleError));
  }

  protected post<T>(body: any, extraResource = ''): Observable<T> {
    extraResource = extraResource ? `/${extraResource}` : '';

    return this._http
      .post<T>(`${this.fullEndpoint}${extraResource}`, body, this.headers)
      .pipe(retry(3), catchError(this.handleError));
  }

  protected patch<T>(body: any, extraResource = ''): Observable<T> {
    extraResource = extraResource ? `/${extraResource}` : '';

    return this._http
      .patch<T>(`${this.fullEndpoint}${extraResource}`, body, this.headers)
      .pipe(retry(3), catchError(this.handleError));
  }

  protected putById<T>(
    id: string,
    body: any = null,
    extraResource = ''
  ): Observable<T> {
    extraResource = extraResource ? `/${extraResource}` : '';

    return this._http
      .put<T>(`${this.fullEndpoint}/${id}${extraResource}`, body, this.headers)
      .pipe(retry(3), catchError(this.handleError));
  }

  protected delete<T>(extraResource = '', query = ''): Observable<T> {
    query = query ? `?${query}` : '';

    extraResource = extraResource ? `/${extraResource}` : '';

    return this._http
      .delete<T>(`${this.fullEndpoint}${extraResource}${query}`, this.headers)
      .pipe(retry(3), catchError(this.handleError));
  }

  protected postBlob(
    body: any,
    extraResource = ''
  ): Observable<HttpResponse<Blob>> {
    const url = `${this.fullEndpoint}${extraResource ? `/${extraResource}` : ''}`;

    return this._http
      .post(url, body,
        {
          ...this.headers,
          observe: 'response' as const,
          responseType: 'blob' as const
        }
      )
      .pipe(retry(3), catchError(this.handleError));
  }

  protected handleError(error: HttpErrorResponse) {
    let errorMessage = 'Algo salió mal; inténtalo de nuevo más tarde.';

    if (error.error instanceof ErrorEvent) {
      console.error('Ocurrió un error:', error.error.message);
      errorMessage = error.error.message;
    } else {
      console.error('Backend retornó código', error.status, ', cuerpo del error:', error.error);

      // Este es el fix: devolvé el error **completo** para que el frontend lo maneje
      return throwError(() => error.error);
    }

    return throwError(() => new Error(errorMessage));
  }
}