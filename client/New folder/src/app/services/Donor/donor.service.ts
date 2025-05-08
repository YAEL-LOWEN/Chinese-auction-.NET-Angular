import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Donor } from '../../models/donor.model';
import { Gift } from '../../models/gift.model';

@Injectable({
  providedIn: 'root'
})
export class DonorService {

  constructor() { }

 
BASE_URL = 'http://localhost:5219/api/Donor';
http: HttpClient = inject(HttpClient);


getAllDonor(): Observable<Donor[]> {
  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  });
  console.log("getAllGift");
  
  return this.http.get<Donor[]>(this.BASE_URL+'/GetAllDonor',{ headers });
}
// http://localhost:5219/api/Donor?id=333
delete(id:number):Observable<boolean>{
  console.log(id);
  
  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  });

  return this.http.delete<boolean>(this.BASE_URL + '?id=' + id, { headers });
}
getById(id:number): Observable<Donor>{
  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  });

  return this.http.get<Donor>(this.BASE_URL+'/GetById/'+id,{ headers });
}

add(donor:Donor): Observable<boolean>{
  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  });
  return this.http.post<boolean>(this.BASE_URL, donor ,{ headers });
}

update(donor:Donor):Observable<boolean>{


  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });
  
return this.http.put<boolean>(this.BASE_URL, donor, { headers });
  }
 

  GetDonorByName(name:string):Observable<Donor[]>{
    console.log("serviseGetByName");
    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });
    return this.http.get<Donor[]>(this.BASE_URL+'/GetDonorByName/'+ name ,{ headers });
  }
  GetDonorByEmail(name:string):Observable<Donor>{
    console.log("serviseGetByName");
    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });
    return this.http.get<Donor>(this.BASE_URL+'/GetDonorByEmail/'+ name ,{ headers });
  }
  GetDonorByGift(name:string):Observable<Donor>{
    console.log("serviseGetByName");
    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });
    return this.http.get<Donor>(this.BASE_URL+'/GetDonorByGift/'+ name ,{ headers });
  }
  // http://localhost:5219/api/Donor/GetMyGift?id=1
  GetMyGift(id:number):Observable<Gift[]>{
    console.log("serviseGetByName");
    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });
    return this.http.get<Gift[]>(this.BASE_URL+'/GetMyGift/'+ '?id=' + id,{ headers });
  }
}
