import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';

@Component({
    selector: 'app-candidate-form',
    templateUrl: './candidate-form.component.html'
})
export class CandidateFormComponent implements OnInit {
    candidateForm!: FormGroup;

    constructor(
        private fb: FormBuilder,
        public dialogRef: MatDialogRef<CandidateFormComponent>
    ) { }

    ngOnInit() {
        this.candidateForm = this.fb.group({
            name: ['', Validators.required],
            email: ['', [Validators.required, Validators.email]]
        });
    }

    onNoClick(): void {
        this.dialogRef.close();
    }

    onSubmit() {
        if (this.candidateForm.valid) {
            this.dialogRef.close(this.candidateForm.value);
        }
    }
}
