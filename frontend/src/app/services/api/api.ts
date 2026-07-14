import { Injectable } from '@angular/core';
import {HttpClient} from '@angular/common/http';
class ApiNames {
  public login = '/Auth/Login';
  public getRoles ='/Role/ListRoles';
  public createRole ='/Role/AddRoles';
  public deleteRole ='/Role/RoleDelete';
  public editRole: string = '/Role/EditRoles';
  public getCourses: string= '/Course/GetAll';
  public addCourse: string= '/Course/Create';
  public deleteCourse: string ='/Course/Delete/';
  public editCourse: string ='/Course/Update/'
  public getAllInstitutions = '/Institutions/GetAll';
  public getAllInstitutionsTypes = '/Institutions/GetInstitutionTypes';
  public createInstitution = '/Institutions/Create';
  public deleteInstitution = (id: number | string) => `/Institutions/Delete/${id}`;
  public updateInstitution = (id: number | string) => `/Institutions/Update/${id}`;


  public getStudents:string='/Auth/ListStudents';
  public registerCertificate: string ='/Certificate/Register';
  public getCertificates: string ='/Certificate/List';

  public getCertificateById = (id: number | string) => `/Certificate/GetById/${id}`;

}
@Injectable({
  providedIn: 'root'
})
export class Api {
  private hostApi = 'https://localhost:44373';
  // private hostApi = 'http://192.168.1.25:5000';
  private api = new ApiNames();
  constructor(private http: HttpClient) {

  }

  login(username: string, password: string) {
    let data = {
      email: username,
      password: password
    }
    return this.http.post(this.hostApi + this.api.login, data)
  }

  getRoles() {
    return this.http.get(this.hostApi + this.api.getRoles);
  }
  createRole(data: any) {
    return this.http.post(this.hostApi + this.api.createRole, data)
  }

  deleteRole(data: any) {
    return this.http.delete(this.hostApi + this.api.deleteRole, {
      headers: { 'Content-Type': 'application/json' },
      body: data
    });
  }

  editRole(data: { roleId: any; roleName: any }) {
      return this.http.put(this.hostApi+ this.api.editRole, data)
  }

  getCourses() {
    return this.http.get(this.hostApi + this.api.getCourses)
  }


  addCourse(result:any) {
    var data ={
      name: result.courseName,
      description: result.courseDescription,
      creditPoint: result.creditPoint,
      creditHours: result.creditHours,
    }
    return this.http.post(this.hostApi + this.api.addCourse,data)
  }

  deleteCourse(id: number) {
    return this.http.delete(this.hostApi+this.api.deleteCourse+id.toString());
  }

  editCourse(result: any,id: number) {
    var data ={
      name: result.courseName,
      description: result.courseDescription,
      creditPoint: result.creditPoint,
      creditHours: result.creditHours,
    }
    return this.http.put(this.hostApi+ this.api.editCourse+id.toString(), data);
  }

  getAllInstitutions() {
    return this.http.get(this.hostApi + this.api.getAllInstitutions);
  }

  getAllInstitutionsTypes() {
    return this.http.get(this.hostApi + this.api.getAllInstitutionsTypes);
  }

  createInstitution(result: any) {

    return this.http.post(this.hostApi + this.api.createInstitution, result,{
      headers: { 'Content-Type': 'application/json' },
    });
  }

  deleteInstitution(id: number) {
    return this.http.delete(this.hostApi + this.api.deleteInstitution(id));
  }


  editInstitution(result: any, id: number) {
    return this.http.put(this.hostApi + this.api.updateInstitution(id), result,{
      headers: { 'Content-Type': 'application/json' },
    });
  }

  getStudents() {
      return this.http.get(this.hostApi + this.api.getStudents);
  }

  registerCertificate(payload: any) {
    return this.http.post(this.hostApi + this.api.registerCertificate,payload);
  }

  getCertificates() {
    return this.http.get(this.hostApi +this.api.getCertificates)
  }

  getCertificateByID(certID: number) {
    return this.http.get(this.hostApi +this.api.getCertificateById(certID));
  }
}
