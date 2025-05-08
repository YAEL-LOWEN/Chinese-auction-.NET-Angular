
import { Gift } from '../models/gift.model';///?
import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Login } from '../models/login.model';
import { Register } from '../models/register';
@Injectable({
  providedIn: 'root'
})
export class AuthService {
  
  BASE_URL = 'http://localhost:5219/api/Auth';
http: HttpClient = inject(HttpClient);

login(request:Login): Observable<{token:string}> {
  console.log("login");
  
  return this.http.post<{token:string}>(this.BASE_URL+'/login',request);
}
register(request:Register): Observable<boolean> {
  console.log("register");
  
  return this.http.post<boolean>(this.BASE_URL+'/register',request);
}


}
