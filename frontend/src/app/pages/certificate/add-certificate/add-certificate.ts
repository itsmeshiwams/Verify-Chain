import { Component, OnInit } from '@angular/core';
import {FormBuilder, FormGroup, Validators, FormArray, ReactiveFormsModule} from '@angular/forms';
import { CommonModule } from '@angular/common';
import {Api} from '../../../services/api/api';
import {ToastrService} from 'ngx-toastr';
import {Router} from '@angular/router';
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

interface Student {
  id: number;
  name: string;
  email: string;
}

interface Course {
  id: number;
  name: string;
  description: string;
  creditPoint: number;
  creditHours:number;
}

@Component({
  selector: 'app-certificate-form',
  templateUrl: './add-certificate.html',
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  styleUrls: ['./add-certificate.css']
})
export class AddCertificate implements OnInit {

  certificateForm!: FormGroup;

  schools: Institution[] = [];
  students: Student[] = [];
  courses: Course[] = [];

  constructor(private fb: FormBuilder,private api:Api,  private toastr: ToastrService,private router: Router) { }

  ngOnInit(): void {
    this.initializeData();
    this.buildForm();
  }


  private initializeData(): void {
      this.api.getCourses().subscribe(
        {
          next:(res:any)=> {
            this.courses=res;
          },
          error:(res:any)=> {
            this.toastr.error("Failed to load courses");
          }
        }
      );
    this.api.getAllInstitutions().subscribe(
      {
        next:(res:any)=> {
          this.schools=res;
        },
        error:(res:any)=> {
          this.toastr.error("Failed to load Colleges");
        }
      }
    );
    this.api.getStudents().subscribe({
      next:(res:any)=> {
        this.students=res.data;
      },
      error:(res:any)=> {
        this.toastr.error("Failed to load students");
      }
    })
  }

  /** Build reactive form */
  private buildForm(): void {
    this.certificateForm = this.fb.group({
      title: ['', Validators.required],
      issuerId: ['', Validators.required],
      belongsToUserID: ['', Validators.required],
      marks: this.fb.array([this.createCourseGroup()])
    });
  }

  /** Getter for FormArray */
  get courseMarks(): FormArray {
    return this.certificateForm.get('marks') as FormArray;
  }

  /** Create a course group for FormArray */
  private createCourseGroup(): FormGroup {
    return this.fb.group({
      courseId: ['', Validators.required],
      obtainedMarks: ['', [Validators.required, Validators.min(0), Validators.max(100)]]
    });
  }

  /** Add a new course row */
  addCourse(): void {
    this.courseMarks.push(this.createCourseGroup());
  }

  /** Remove a course row */
  removeCourse(index: number): void {
    if (this.courseMarks.length > 1) {
      this.courseMarks.removeAt(index);
    }
  }

  /** Submit form */
  submit(): void {
    if (this.certificateForm.invalid) {
      this.certificateForm.markAllAsTouched();
      return;
    }

    const payload = this.certificateForm.value;
    this.api.registerCertificate(payload).subscribe({
      next:(res:any)=> {
        this.toastr.success(res.message);
        this.router.navigate(['/dashboard/certificate']);
      },
      error:(res:any)=> {
        this.toastr.error(res.message);
      }
    })
  }

}
