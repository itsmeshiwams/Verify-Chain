import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ViewCertificate } from './view-certificate';

describe('ViewCertificate', () => {
  let component: ViewCertificate;
  let fixture: ComponentFixture<ViewCertificate>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ViewCertificate]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ViewCertificate);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
