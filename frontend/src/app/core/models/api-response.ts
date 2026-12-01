export interface ApiResponse<T = null> {
  success: boolean;
  message: string | null;
  response?: T | null;
  serverDate: string;
  referenceNo: string;
}
