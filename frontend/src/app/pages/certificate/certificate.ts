import {Component, OnInit} from '@angular/core';
import {Router, RouterLink} from '@angular/router';
import {Api} from '../../services/api/api';
import {ToastrService} from 'ngx-toastr';
import {CertificateCard} from './certificate-card/certificate-card';
import {CommonModule} from '@angular/common';


export interface CertificateResponse {
  success: boolean;
  total: number;
  items: Certificate[];
}

export interface Certificate {
  id: number;
  title: string;
  userID: number;
  userName: string;
  issuerId: number;
  issuerName: string;
  issuedAt: string; // ISO Date string
  isRevoked: boolean;
  marks: Mark[];
}

export interface Mark {
  id: number;
  courseId: number;
  creditPoint: number;
  creditHours: number;
  courseName: string;
  obtainedMarks: number;
}



@Component({
  selector: 'app-certificate',
  imports: [
    CommonModule,
    RouterLink,
    CertificateCard
  ],
  standalone:true,
  templateUrl: './certificate.html',
  styleUrl: './certificate.css'
})
export class Certificate implements OnInit {

  data: Certificate[]=[];
  constructor(private router: Router,private api:Api,private toastr:ToastrService) { }

  ngOnInit(): void {
    this.api.getCertificates().subscribe({
      next: (res:any) => {
        this.data = res.items;
      },
      error:(err:any) => {
        this.toastr.error(err.message);
      }
    });
  }


  viewCertificate($event: number) {

  }

  deleteCertificate($event: number) {

  }
}
