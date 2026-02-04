import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { Department } from '../../../core/models/employee.model';

@Component({
    selector: 'app-job-form',
    templateUrl: './job-form.component.html'
})
export class JobFormComponent implements OnInit {
    jobForm!: FormGroup;

    constructor(
        private fb: FormBuilder,
        public dialogRef: MatDialogRef<JobFormComponent>,
        @Inject(MAT_DIALOG_DATA) public data: { departments: Department[] }
    ) { }

    ngOnInit() {
        this.jobForm = this.fb.group({
            title: ['', Validators.required],
            departmentId: ['', Validators.required]
        });
    }

    onNoClick(): void {
        this.dialogRef.close();
    }

    onSubmit() {
        if (this.jobForm.valid) {
            this.dialogRef.close(this.jobForm.value);
        }
    }
}
