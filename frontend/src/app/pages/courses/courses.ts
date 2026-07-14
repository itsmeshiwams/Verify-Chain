import { Component, OnInit, ViewChild } from '@angular/core';
import { Api } from '../../services/api/api';
import { ToastrService } from 'ngx-toastr';
import { MatDialog } from '@angular/material/dialog';
import { AgGridAngular } from 'ag-grid-angular';
import { ColDef, ICellRendererParams, GridOptions } from 'ag-grid-community';
import {CourseDialogComponent} from './course-dialog/course-dialog';

interface Course {
  id: number;
  name: string;
  description: string;
  creditPoint: number;
  creditHours:number;
}

@Component({
  selector: 'app-courses',
  templateUrl: './courses.html',
  styleUrls: ['./courses.css'],
  imports: [
    AgGridAngular
  ]
})
export class CoursesComponent implements OnInit {
  @ViewChild(AgGridAngular) agGrid!: AgGridAngular;

  rowData: Course[] = [];

  columnDefs: ColDef<Course>[] = [
    { headerName: 'ID', field: 'id', width: 80, flex: 0 },
    { headerName: 'Name', field: 'name' ,flex: 1},
    { headerName: 'Credit Hours', field: 'creditHours' ,flex: 1},
    { headerName: 'Credit Point', field: 'creditPoint' ,flex: 1},
    { headerName: 'Description', field: 'description',flex: 3 },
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

  constructor(
    private api: Api,
    private toastr: ToastrService,
    private dialog: MatDialog
  ) {}

  ngOnInit(): void {
    this.loadCourses();
  }

  loadCourses() {
    this.api.getCourses().subscribe({
      next: (res: any) => {
        this.rowData = res;

      },
      error: err => {
        this.toastr.error(err.message);
      }
    });
  }


  onCellClicked(params: any) {
    if (params.colDef.colId === 'actions') {
      const action = (params.event.target as HTMLElement).closest('button')?.dataset['action'];

      if (action === 'edit') this.editCourse(params.data);
      if (action === 'delete') this.deleteCourse(params.data);
    }
  }


  editCourse(course: Course) {
    console.log('Editing course:', course);
    const dialogRef = this.dialog.open(CourseDialogComponent, {
      panelClass: 'dialog-container',
      width: '420px',
      data: course
    });


    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.api.editCourse(result,course.id).subscribe({
          next: (res: any) => {
            this.loadCourses();
            this.toastr.success(res.message)

          },
          error: (err: any) => this.toastr.error(err)
        });
      }
    });

  }

  deleteCourse(course: Course) {
    this.api.deleteCourse(course.id).subscribe({
      next: (res: any) => {
        this.toastr.success("Course has been deleted.");
        this.rowData.splice(this.rowData.indexOf(course), 1);
        this.rowData = [...this.rowData];
      },
      error: err => {
        this.toastr.error(err.message);
      }
    })
  }

  createCourse(): void {
    const dialogRef = this.dialog.open(CourseDialogComponent, {
      panelClass: 'dialog-container',
      width: '420px',
      data: null,
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.api.addCourse(result).subscribe({
          next: (res: any) => {
            this.loadCourses();
            this.toastr.success(res.message)

          },
          error: (err: any) => this.toastr.error(err)
        });
      }
    });

  }




}
