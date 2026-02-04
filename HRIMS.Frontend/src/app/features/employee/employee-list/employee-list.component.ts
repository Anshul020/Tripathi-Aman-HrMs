import { Component, OnInit, ViewChild } from '@angular/core';
import { EmployeeService } from '../../../core/services/employee.service';
import { Employee, Department } from '../../../core/models/employee.model';
import { MatTableDataSource } from '@angular/material/table';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { EmployeeFormComponent } from '../employee-form/employee-form.component';

@Component({
    selector: 'app-employee-list',
    templateUrl: './employee-list.component.html',
    styleUrls: ['./employee-list.component.css']
})
export class EmployeeListComponent implements OnInit {
    displayedColumns = ['fullName', 'email', 'department', 'role', 'status', 'actions'];
    dataSource = new MatTableDataSource<Employee>();
    departments: Department[] = [];

    @ViewChild(MatPaginator) paginator!: MatPaginator;
    @ViewChild(MatSort) sort!: MatSort;

    constructor(
        private employeeService: EmployeeService,
        private dialog: MatDialog,
        private snackBar: MatSnackBar
    ) { }

    ngOnInit() {
        this.loadEmployees();
        this.loadDepartments();
    }

    loadEmployees() {
        this.employeeService.getEmployees().subscribe(data => {
            this.dataSource.data = data;
            this.dataSource.paginator = this.paginator;
            this.dataSource.sort = this.sort;
        });
    }

    loadDepartments() {
        this.employeeService.getDepartments().subscribe(depts => this.departments = depts);
    }

    openAddDialog() {
        const dialogRef = this.dialog.open(EmployeeFormComponent, {
            width: '400px',
            data: { departments: this.departments }
        });

        dialogRef.afterClosed().subscribe(result => {
            if (result) {
                this.employeeService.createEmployee(result).subscribe(() => {
                    this.loadEmployees();
                    this.snackBar.open('Employee added successfully', 'Close', { duration: 3000 });
                });
            }
        });
    }

    openEditDialog(employee: Employee) {
        const dialogRef = this.dialog.open(EmployeeFormComponent, {
            width: '400px',
            data: { employee, departments: this.departments }
        });

        dialogRef.afterClosed().subscribe(result => {
            if (result) {
                this.employeeService.updateEmployee(employee.id, result).subscribe(() => {
                    this.loadEmployees();
                    this.snackBar.open('Employee updated successfully', 'Close', { duration: 3000 });
                });
            }
        });
    }

    deleteEmployee(id: number) {
        if (confirm('Are you sure you want to delete this employee?')) {
            this.employeeService.deleteEmployee(id).subscribe(() => {
                this.loadEmployees();
                this.snackBar.open('Employee deleted successfully', 'Close', { duration: 3000 });
            });
        }
    }

    applySearch(event: Event) {
        const filterValue = (event.target as HTMLInputElement).value;
        this.dataSource.filter = filterValue.trim().toLowerCase();
    }

    applyDept(event: any) {
        const deptId = event.value;
        this.employeeService.getEmployees(undefined, deptId).subscribe(data => this.dataSource.data = data);
    }
}
