import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-course-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule
  ],
  templateUrl: './course-dialog.html',
  styleUrls: ['./course-dialog.css']
})
export class CourseDialogComponent {
  courseForm: FormGroup;
  isEdit: boolean = false;

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<CourseDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any
  ) {
    this.isEdit = !!data; // true if editing

    this.courseForm = this.fb.group({
      courseName: [data?.name || '', [Validators.required, Validators.maxLength(100)]],
      courseDescription: [data?.description || '', [Validators.required, Validators.maxLength(500)]],
      creditPoint: [data?.creditPoint || '', [Validators.required, Validators.maxLength(5)]],
      creditHours: [data?.creditHours || '', [Validators.required, Validators.maxLength(5)]],
    });
  }

  onSave() {
    if (this.courseForm.valid) {
      this.dialogRef.close(this.courseForm.value); // return course data to caller
    }
  }

  onCancel() {
    this.dialogRef.close(null); // close dialog without saving
  }
}
