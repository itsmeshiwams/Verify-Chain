import {Component, OnInit} from '@angular/core';
import {Api} from '../../services/api/api';
import {ToastrService} from 'ngx-toastr';
import {MatDialog} from '@angular/material/dialog';
import {ColDef, GridOptions, ICellRendererParams} from 'ag-grid-community';
import {AgGridAngular} from 'ag-grid-angular';
import {InstitutionDialog} from './institution-dialog/institution-dialog';

interface Institution {
  id: number;
  name: string;
  shortCode: string;
  type: number;
  country: string;
  isVerified: boolean;
  createdAt: string;
  address: string | null;
}

@Component({
  selector: 'app-institutions',
  standalone: true,
  imports: [
    AgGridAngular
  ],
  templateUrl: './institutions.html',
  styleUrl: './institutions.css'
})



export class Institutions implements OnInit {
  ngOnInit(): void {
    this.loadInstitutions();
  }
  institutions: Institution[] =[];
  constructor(private api:Api, private toastr: ToastrService, private matdialog: MatDialog) { }

  columnDefs = [
    { headerName: 'ID', field: 'id', width: 80, flex: 0 },
    { headerName: 'Name', field: 'name', flex: 1},
    { headerName: 'ShortCode', field: 'shortCode', flex: 0},
    { headerName: 'Type', field: 'typeName', flex: 0},
    { headerName: 'Country', field: 'country', flex: 0},
    // { headerName: 'IsVerified', field: 'isVerified', flex: 0},

    // { headerName: 'CreatedAt', field: 'createdAt', flex: 1},
    { headerName: 'Address', field: 'address', flex: 1},
    {
      headerName: 'Actions',
      colId: 'actions',
      cellRenderer: (params: ICellRendererParams) => {
        return `
          <button class="btn btn-sm btn-primary me-2" data-action="edit" (click)="row">
            <i class="bi bi-pencil"></i>
          </button>
          <button class="btn btn-sm btn-danger" data-action="delete">
            <i class="bi bi-trash"></i>
          </button>
        `;
      },

      filter: false,
      sortable: false,
      width: 120,
      flex: 0
    }
  ];
  defaultColDef: ColDef = {
    resizable: true,
    sortable: true,
    filter: true,
    minWidth: 120,
    flex: 1,
  };

  gridOptions: GridOptions = {
    domLayout: 'autoHeight'
  };


  private loadInstitutions() {
    this.api.getAllInstitutions().subscribe({
      next: (res: any) => {
        this.institutions = res;
      },
      error: (err) => {
        this.toastr.error(err.message);
      }
    })
  }

  onCellClicked(params: any) {
    if (params.colDef.colId === 'actions') {
      const action = (params.event.target as HTMLElement).closest('button')?.dataset['action'];

      if (action === 'edit') this.editInstitution(params.data);
      if (action === 'delete') this.deleteInstitution(params.data);
    }
  }


  createInstitution() {
    const dialogRef = this.matdialog.open(InstitutionDialog,{
      panelClass: 'dialog-container',
      width: '700px',
      data: null,
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        try{
          this.api.createInstitution(result).subscribe({
            next: (res: any) => {
              this.loadInstitutions();
              this.toastr.success(res.message)

            },
            error: (err: any) => this.toastr.error(err[0].message)
          });
        }catch(err:any) {
          this.toastr.error(err);

        }

      }
    });
  }

  private deleteInstitution(data:Institution) {
    this.api.deleteInstitution(data.id).subscribe({
      next: (res: any) => {
        this.loadInstitutions();
        this.toastr.success(res.message)
      },
      error: (err: any) => {
        this.toastr.error(err);
      }
    })
  }

  private editInstitution(oldData:Institution) {
    const dialogRef = this.matdialog.open(InstitutionDialog,{
      panelClass: 'dialog-container',
      width: '700px',
      data:oldData
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        try{
          this.api.editInstitution(result,oldData.id).subscribe({
            next: (res: any) => {
              this.loadInstitutions();
              this.toastr.success(res.message)

            },
            error: (err: any) => this.toastr.error(err[0].message)
          });
        }catch(err:any) {
          this.toastr.error(err);

        }

      }
    });
  }
}
