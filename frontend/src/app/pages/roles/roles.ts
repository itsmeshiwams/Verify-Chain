import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { Api } from '../../services/api/api';
import {RoleFormDialog} from './role-form-dialog/role-form-dialog';
import {MatDialogModule,MatDialog} from '@angular/material/dialog';
import {ToastrService} from 'ngx-toastr';


interface Role {
  id: number;
  name: string;
}

@Component({
  selector: 'app-roles',
  standalone: true,
  imports: [
    CommonModule,   // required for *ngFor / *ngIf
    MatCardModule,
    MatIconModule,
    MatDialogModule,
  ],
  templateUrl: './roles.html',
  styleUrls: ['./roles.css']  // ✅ plural
})
export class RolesComponent implements OnInit {
  roles: Role[] = [];

  constructor(private api: Api,private dialog: MatDialog, private toastr: ToastrService) { }

  ngOnInit(): void {
    this.api.getRoles().subscribe({
      next: (response: any) => {
        console.log(response);
        this.roles = response.data;
      },
      error: (error: any) => console.log(error)
    });
  }

  createRole(): void {
    console.log('Create role clicked');
    const dialogRef = this.dialog.open(RoleFormDialog, {
      panelClass: 'dialog-container',
      width: '420px',
      data: { isEdit: false }
    });


    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        var data ={
          "roleName": result.name,
        };
        this.api.createRole(data).subscribe({
          next: (response: any) => {
            this.toastr.success(response.message);
          },
          error: (error: any)=> {
            this.toastr.error(error);
          }
        });
      }
    });
  }

  editRole(role: Role): void {
    const dialogRef = this.dialog.open(RoleFormDialog, {
      panelClass: 'dialog-container',
      width: '420px',
      data: { roleName: role.name, id: role.id, isEdit: true }
    });


    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        var data ={
          "roleId": result.id,
          "roleName": result.name,
        }
        this.api.editRole(data).subscribe({
          next: (response: any) => {
            this.toastr.success(response.message);
          },
          error: (error: any)=> {
            this.toastr.error(error);
          }
        });
      }
    });
  }

  deleteRole(id: number, index: number): void {
    var data={
      "roleId": id
    }
    this.api.deleteRole(data).subscribe({
      next: (response: any) => {
        this.toastr.success(response.message);
        this.roles.splice(index, 1);
      },
      error: (error: any) => {
        if (error.status === 500) {
          console.error('Server error', error);
          return; // Do not show toast
        }

        // Show toast for other errors (400, 401, 404, etc.)
        const message =
          error?.error?.message ||
          error?.error?.errors?.join(', ') ||
          'An error occurred';
        this.toastr.error(message, 'Error');
      }
    })
  }
}
