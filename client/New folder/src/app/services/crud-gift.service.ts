
import { Gift } from '../models/gift.model';///?
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Category } from '../models/category.model';
@Injectable({
  providedIn: 'root'
})
export class CrudGiftService {


  

BASE_URL = 'http://localhost:5219/api/Gift';
http: HttpClient = inject(HttpClient);


getAllGift(): Observable<Gift[]> {
  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  });
  console.log("getAllGift");
  
  return this.http.get<Gift[]>(this.BASE_URL+'/GetAllGift', { headers });
}


getAllCategory():Observable<Category[]>{
  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  });
  return this.http.get<Category[]>(this.BASE_URL+'/getAllCategory', { headers });
}

getById(id:number): Observable<Gift>{
  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  });
  return this.http.get<Gift>(this.BASE_URL+'/GetById/'+id, { headers });
}

update(gift:Gift):Observable<boolean>{


  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });
  
return this.http.put<boolean>(this.BASE_URL, gift, { headers });
  }


delete(id:number):Observable<boolean>{
  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  });

  return this.http.delete<boolean>(this.BASE_URL + '?id=' + id, { headers });
}


add(gift:Gift): Observable<boolean>{
  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  });
  return this.http.post<boolean>(this.BASE_URL, gift ,{ headers });
}

GetByName(name:string):Observable<Gift[]>{
  console.log("serviseGetByName");
  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  });
  return this.http.get<Gift[]>(this.BASE_URL+'/GetByName/'+ name ,{ headers });
}
GetByNumBuyer(NumBuyer:number):Observable<Gift[]>{
  console.log("serviseGetByNumBuyer");
  
  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  });
  return this.http.get<Gift[]>(this.BASE_URL+'/GetByNumBuyer/'+ NumBuyer ,{ headers });
  
}
GetByDonorName(Donor:string):Observable<Gift[]>{
  console.log("serviseGetByDonorName");
  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  });
  return this.http.get<Gift[]>(this.BASE_URL+'/GetByDonorName/'+ Donor ,{ headers });
}
}

