import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators , FormGroup} from '@angular/forms';
import {MatDialogRef, MAT_DIALOG_DATA, MatDialogContent, MatDialogActions} from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';



export interface RoleFormData {
  id: number;
  name?: string;
}

@Component({
  selector: 'app-role-form-dialog',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
  ],
  templateUrl: './role-form-dialog.html',
  styleUrl: './role-form-dialog.css'
})
export class RoleFormDialog {
  form: FormGroup;
  isEdit: boolean = false;

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<RoleFormDialog>,
    @Inject(MAT_DIALOG_DATA) public data: { roleName?: string , id?: number }
  ) {
    this.isEdit = !!data?.roleName;
    this.form = this.fb.group({
      name: [data?.roleName || '', [Validators.required, Validators.maxLength(80)]],
      id: [data?.id || '', [Validators.required, Validators.maxLength(80)]]
    });
  }

  onSave() {
    if (this.form.valid) {
      console.warn(this.form.value);
      this.dialogRef.close(this.form.value); // return role data
    }
  }

  onCancel() {
    this.dialogRef.close(null);
  }
}
