import { Component, EventEmitter, Input, Output } from '@angular/core';
import {Certificate} from '../certificate';
import {DatePipe} from '@angular/common';
import {RouterLink} from '@angular/router'; Certificate
@Component({
  selector: 'app-certificate-card',
  imports: [
    DatePipe,
    RouterLink
  ],
  templateUrl: './certificate-card.html',
  styleUrl: './certificate-card.css'
})
export class CertificateCard {
  @Input() certificate!: Certificate;

  @Output() view = new EventEmitter<number>();
  @Output() delete = new EventEmitter<number>();

  onView(): void {
    this.view.emit(this.certificate.id);
  }

  onDelete(): void {
    this.delete.emit(this.certificate.id);
  }

  protected readonly JSON = JSON;
}
