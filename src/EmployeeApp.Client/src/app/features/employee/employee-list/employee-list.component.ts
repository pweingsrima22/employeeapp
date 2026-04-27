import { Component, inject, OnInit, ViewChild } from '@angular/core';
import { DatePipe } from '@angular/common';
import { EmployeeService } from '../../../../core/services/employee.service';
import { MatDialog } from '@angular/material/dialog';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { Employee } from '../../../../shared/models/employee.model';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSnackBar } from '@angular/material/snack-bar';
import { EmployeeDetailComponent } from '../employee-detail/employee-detail.component';
import { EmployeeAddComponent } from '../employee-add/employee-add.component';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  templateUrl: './employee-list.component.html',
  styleUrl: './employee-list.component.css',
  imports: [DatePipe, MatTableModule, MatPaginatorModule, MatButtonModule],
})
export class EmployeeListComponent {
  private employeeService = inject(EmployeeService);
  private dialog = inject(MatDialog);
  private snackBar = inject(MatSnackBar);

  displayedColumns: string[] = ['id', 'fullName', 'address', 'birthDate', 'age', 'actions'];
  dataSource = new MatTableDataSource<Employee>([]);
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  pageSizeOptions = [5, 10, 20];
  totalCount = 0;

  ngAfterViewInit() {
    this.loadEmployees(1, this.paginator.pageSize || 10);
    this.paginator.page.subscribe(() => {
      const pageIndex = this.paginator.pageIndex + 1;
      const pageSize = this.paginator.pageSize;
      this.loadEmployees(pageIndex, pageSize);
    });
  }

  loadEmployees(page: number, pageSize: number) {
    this.employeeService.getEmployees(page, pageSize).subscribe({
      next: (response) => {
        this.dataSource.data = response.data;
        this.totalCount = response.count;
      },
      error: (error) => console.error(error),
    });
  }

  getRowIndex(i: number): number {
    const pageIndex = this.paginator?.pageIndex;
    const pageSize = this.paginator?.pageSize;
    return pageIndex * pageSize + i + 1;
  }

  openAddDialog() {
    const dialogRef = this.dialog.open(EmployeeAddComponent, {
      height: '500px',
      width: '600px',
      disableClose: true,
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.employeeService.createEmployee(result).subscribe({
          next: (created) => {
            this.snackBar.open('บันทึกข้อมูลสำเร็จ', 'ปิด', {
              duration: 3000,
              panelClass: ['snackbar-success'],
            });
            this.loadEmployees(1, this.paginator.pageSize || 10);
          },
          error: () => {
            this.snackBar.open('เกิดข้อผิดพลาดในการบันทึก', 'ปิด', {
              duration: 3000,
              panelClass: ['snackbar-error'],
            });
          },
        });
      }
    });
  }

  openDetailDialog(employee: Employee) {
    this.dialog.open(EmployeeDetailComponent, {
      data: employee,
      height: '500px',
      width: '600px',
      disableClose: true,
    });
  }
}
