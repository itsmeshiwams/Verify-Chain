import { Component, OnInit } from '@angular/core';
import {ActivatedRoute, Router} from '@angular/router';
import {Api} from '../../../services/api/api';
import {ToastrService} from 'ngx-toastr';
import {DatePipe, NgForOf, NgOptimizedImage} from '@angular/common';
import { QRCodeComponent  } from 'angularx-qrcode';
export interface Mark {
  id: number;
  courseId: number;
  creditPoint: number;
  creditHours: number;
  courseName: string;
  obtainedMarks: number;
}

interface GradeInfo {
  letter: string;
  gradePoint: number;
  remark: string;
}


export interface Certificate {
  id: number;
  title: string;
  userID: number;
  userName: string;
  issuerId: number;
  certificateHash: string;
  issuerName: string;
  issuedAt: string;
  isRevoked: boolean;
  marks: Mark[];
}

@Component({
  selector: 'app-view-certificate',
  templateUrl: './view-certificate.html',
  imports: [
    NgForOf,
    DatePipe,
    QRCodeComponent,
    NgOptimizedImage
  ],
  styleUrls: ['./view-certificate.css']
})
export class ViewCertificate implements OnInit {
  certificate!: Certificate ;
  certID!: number;

  constructor(private route: ActivatedRoute, private api: Api,private toastr: ToastrService) { }
  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    this.certID = id ? Number(id) : 0;

    if (this.certID > 0) {
      this.api.getCertificateByID(this.certID).subscribe({
        next: (res: any) => {
          this.certificate = res.data;
        },
        error: (err: any) => {
          this.toastr.error(err.message);
        }
      })
    }
    console.log(this.certificate);

  }

  getGrade(obtainedMarks: number): GradeInfo {
    if (obtainedMarks >= 90) {
      return { letter: 'A+', gradePoint: 4, remark: 'Outstanding' };
    }
    if (obtainedMarks >= 80) {
      return { letter: 'A', gradePoint: 3.7, remark: 'Excellent' };
    }
    if (obtainedMarks >= 70) {
      return { letter: 'B+', gradePoint: 3.3, remark: 'Very Good' };
    }
    if (obtainedMarks >= 60) {
      return { letter: 'B', gradePoint: 3, remark: 'Good' };
    }
    if (obtainedMarks >= 50) {
      return { letter: 'C+', gradePoint: 2.7, remark: 'Satisfactory' };
    }
    if (obtainedMarks >= 40) {
      return { letter: 'C', gradePoint: 2.3, remark: 'Pass*' };
    }
    return { letter: 'F', gradePoint: 0, remark: 'Fail' };
  }

  get totalCredits(){
    return this.certificate.marks.reduce((sum,mark)=> sum + mark.creditPoint,0);
  }

  get getGPA(): string {
    const total = this.certificate.marks
      .map((mark: any) => this.getGrade(mark.obtainedMarks).gradePoint)
      .reduce((a: number, b: number) => a + b, 0);

    const gpa = total / this.certificate.marks.length;

    return gpa.toFixed(2);
  }

  protected readonly Date = Date;
}
