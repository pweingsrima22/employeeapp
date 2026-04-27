import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Employee, EmployeeCreate, PaginatedResult } from '../../shared/models/employee.model';

@Injectable({
  providedIn: 'root',
})
export class EmployeeService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/employees`;

  getEmployee(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  getEmployees(page: number, pageSize: number): Observable<PaginatedResult<Employee>> {
    let params = new HttpParams();
    params = params.append('page', page);
    params = params.append('pageSize', pageSize);
    return this.http.get<PaginatedResult<Employee>>(this.apiUrl, {params});
  }

   createEmployee(employee: EmployeeCreate): Observable<Employee> {
    return this.http.post<Employee>(this.apiUrl, employee);
  }

  // getEmployee(id: number): Observable<Result<Employee>> {
  //   return this.http.get<Result<Employee>>(`${this.apiUrl}/${id}`);
  // }

  // createEmployee(employee: Partial<Employee>): Observable<Result<Employee>> {
  //   return this.http.post<Result<Employee>>(this.apiUrl, employee);
  // }

  // getProduct(id: number) {
  //   return this.http.get<Product>(this.baseUrl + 'products/' + id);
  // }



}
