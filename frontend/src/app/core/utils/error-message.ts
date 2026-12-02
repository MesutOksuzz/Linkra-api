import { HttpErrorResponse } from '@angular/common/http';
import { ApiResponse } from '../models/api-response';

export function getErrorMessage(error: HttpErrorResponse): string {
  if (error.status === 0 || error.status === 502 || error.status === 503 || error.status === 504) {
    return 'Sunucuya ulaşılamadı. Lütfen daha sonra tekrar deneyin.';
  }

  const body = error.error as ApiResponse | null;
  return body?.message ?? 'Beklenmeyen bir hata oluştu.';
}
