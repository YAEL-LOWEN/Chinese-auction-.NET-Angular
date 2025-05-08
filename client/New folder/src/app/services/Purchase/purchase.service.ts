import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Purchase } from '../../models/purchase.model';
import { GiftPurchase } from '../../models/giftPurchase.model';
import { Gift } from '../../models/gift.model';
import { Purchase_Buyer } from '../../models/purchase_Buyer.model';
import { WinnerDetalis } from '../../models/winnerDetalis.model';

@Injectable({
  providedIn: 'root'
})
export class PurchaseService {

  BASE_URL_pur = 'http://localhost:5219/api/Purchase';

  BASE_URL_cart = 'http://localhost:5219/api/ShoppingCart';
http: HttpClient = inject(HttpClient);
  
  GetAllPurchase():Observable<Purchase[]>{
    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });
    console.log(headers);
    
    return this.http.get<Purchase[]>(this. BASE_URL_pur+'/GetAllPurchase',{ headers });
  }
  GetShoppingCartByUser():Observable<GiftPurchase[]>{
    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });
    console.log(headers);
    
    return this.http.get<GiftPurchase[]>(this. BASE_URL_cart+'/GetShoppingCartByUser',{ headers });
  }
  createPurchase(giftId:number,amount:number): Observable<any>{
    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });
    return this.http.post<any>(this.BASE_URL_pur+'/createPurchas/'+ giftId+"/"+amount,{},{ headers });
  }
   // http://localhost:5219/api/ShoppingCart/createPurchas/1/1
   createShoppingCart(giftId:number): Observable<any>{
    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });
    console.log(headers);
    
    return this.http.post<any>(this.BASE_URL_cart+'/createShoppingCart/'+ giftId,{},{ headers });
  }
  
  // http://localhost:5219/api/ShoppingCart
  updateShoppingCart(ShoppingCart:Purchase):Observable<any>{


    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
      const headers = new HttpHeaders({
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      });
    
  return this.http.put<any>(this.BASE_URL_cart , ShoppingCart, { headers });
    }
  
  // http://localhost:5219/api/ShoppingCart?id=1
 deleteShoppingCart(id:number):Observable<boolean>{
    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });
  
    return this.http.delete<boolean>(this.BASE_URL_cart + '?id=' + id, { headers });
  }
  // http://localhost:5219/api/ShoppingCart/Purchese
  Purchese(): Observable<any>{
    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });

    
    return this.http.post<any>(this.BASE_URL_cart+'/Purchese/',{},{ headers });
  }

  // http://localhost:5219/api/Purchase/raffle
  
 raffle() : Observable<any>{
    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });

    
    return this.http.post<any>(this.BASE_URL_pur+'/raffle/',{},{ headers });
  }

  // http://localhost:5219/api/Purchase/PurchaseDetails?GiftId=28

  PurchaseDetails(GiftId:number) : Observable<any>{
    console.log("serPurchaseDetails");
    
    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });
     return this.http.post<any>(this.BASE_URL_pur+'/PurchaseDetails/?GiftId='+GiftId,{},{ headers });
  }   
  
  // http://localhost:5219/api/Purchase/sortByNumBuyer

  sortByNumBuyer(): Observable<Purchase_Buyer[]>{
    const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage
  
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    });
    return this.http.get<Purchase_Buyer[]>(this.BASE_URL_pur+'/sortByNumBuyer',{ headers });
  }

  
  // http://localhost:5219/api/Purchase/getWinnerDetalis
  
 getWinnerDetalis (): Observable<WinnerDetalis[]>{
  const token = localStorage.getItem("token:"); // קבלת האסימון מה-localStorage

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  });
  return this.http.get<WinnerDetalis[]>(this.BASE_URL_pur+'/getWinnerDetalis',{ headers });
}
}
