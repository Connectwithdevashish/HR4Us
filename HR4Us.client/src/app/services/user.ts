import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { usercred, userLogInModel, UserRegisterModel } from '../_model/user_model';

@Injectable({
  providedIn: 'root'
})
export class User {
  
  constructor(private http: HttpClient) {
  }

  urls: string = environment.apiurl;

  register(_data: UserRegisterModel){
    return this.http.post(this.urls, _data);
  }

  logIn(_data: userLogInModel){
    return this.http.post<usercred>(this.urls, _data);
  }
}
