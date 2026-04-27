export interface Employee {
  id: number;
  fullName: string;
  address: string;
  birthDate: string; 
  age: number;
}

export interface EmployeeCreate {
  firstName: string;
  lastName: string;
  birthDate: string;   
  address: string;
}

export interface PaginatedResult<T> {
  pageNumber: number;
  pageSize: number;
  count: number;
  data: T[];
}

export interface Result<T> {
  success: boolean;
  message?: string;
  data?: T;
}