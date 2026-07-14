import {Component, OnInit, Input, Inject} from '@angular/core';
import {FormBuilder, FormGroup, ReactiveFormsModule, Validators} from '@angular/forms';
import {Api} from '../../../services/api/api';
import {ToastrService} from 'ngx-toastr';
import {CommonModule} from '@angular/common';
import {MatSlideToggle} from '@angular/material/slide-toggle';
import {MAT_DIALOG_DATA, MatDialogRef} from '@angular/material/dialog';

interface InstitutionsTypes{
  id: number;
  name: string;
}
@Component({
  selector: 'app-institution-dialog',
  imports: [CommonModule, ReactiveFormsModule, MatSlideToggle],
  templateUrl: './institution-dialog.html',
  styleUrl: './institution-dialog.css'
})
export class InstitutionDialog {
  @Input() isEdit = false;

  institutionForm!: FormGroup;
  institutionTypes:InstitutionsTypes[]=[];


  constructor(private fb: FormBuilder,private api:Api,private toastr: ToastrService,private dialogRef: MatDialogRef<InstitutionDialog>,
              @Inject(MAT_DIALOG_DATA) public data: any) {
    this.isEdit = data != null;

    this.institutionForm = this.fb.group({
      name: [data.name || '', [Validators.required, Validators.maxLength(200)]],
      address: [data.address ||'', [Validators.required, Validators.maxLength(200)]],
      shortCode: [data.shortCode ||'', [Validators.required, Validators.maxLength(20)]],
      type: [data.type || '', Validators.required],
      country: [data.country || 'Nepal', Validators.maxLength(100)],
      isVerified: [data.isVerified || false],
    });
  }

  ngOnInit(): void {

    this.loadTypes();

  }

  onSave() {
    if (this.institutionForm.valid) {
      this.dialogRef.close(this.institutionForm.value);
    }
  }

  onCancel() {
    this.dialogRef.close(null);
  }

  private loadTypes() {
    this.api.getAllInstitutionsTypes().subscribe({
      next: (res:any) => {
        this.institutionTypes = res;
      },
      error: (err:any) => {
        this.toastr.error(err.message);
      }
      }
    )
  }
}
