import { ChangeDetectionStrategy, ChangeDetectorRef, Component, inject } from '@angular/core';
import { Gift } from '../../models/gift.model';
import { CrudGiftService } from '../../services/crud-gift.service';
import {  MessageService, SelectItem } from 'primeng/api';
import { PurchaseService } from '../../services/Purchase/purchase.service';
import { ActivatedRoute, Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { TableRowSelectEvent } from 'primeng/table';
import { OverlayPanel } from 'primeng/overlaypanel';
import { GiftPurchase } from '../../models/giftPurchase.model';
import { BehaviorSubject, Observable, of } from 'rxjs';


@Component({
  selector: 'app-products',
  templateUrl: './products.component.html',
  styleUrl: './products.component.css'
  // changeDetection: ChangeDetectionStrategy.OnPush // הגדרה זו מגבילה את בדיקת השינויים

})
export class ProductsComponent {
  constructor( private messageService: MessageService, private cdr: ChangeDetectorRef) {}
  router: Router = inject(Router);
  products!:Gift[]
  CrudGiftServ: CrudGiftService = inject(CrudGiftService);
   PurchaseSer: PurchaseService = inject(PurchaseService);
   activatedRoute: ActivatedRoute = inject(ActivatedRoute);
   sortOptions!: SelectItem[];
   isRaffle:boolean=false
  sortOrder!: number;

  sortField!: string;
  listShoppingCart$:GiftPurchase[]=[]
  

  
  onRowSelect(event: TableRowSelectEvent, op: OverlayPanel) {
    this.messageService.add({ severity: 'info', summary: 'Product Selected', detail: event.data.name });
    op.hide();
}

  ngOnInit(){
       
    this.getData();    
   }
   getData(){
   this.CrudGiftServ.getAllGift().subscribe({
             
    next: (gifts) => {  this. products=gifts
  
      if(this.products[1].winnerName!=null){
        this.isRaffle=true;
      }
      
       this.PurchaseSer.GetShoppingCartByUser().subscribe((gifts)=>{ 

            this. listShoppingCart$=gifts
          
            
            this.cdr.markForCheck()
            
     });
    },
    error: (error) => {
      if (error.status === 401) {
        this.messageService.add({ severity: 'error', summary: 'Error', detail: '  אינך רשאי לצפות בדף זה בבקשה הכנס כמשתמש ' });
       
        setTimeout(() => {
          this.router.navigate(['Login']); 
        }, 1000)
      }  
    
    }})
    
  // this.PurchaseSer.GetShoppingCartByUser().subscribe({
  //   next: (gifts) => {
  //     this.listShoppingCart$.next(gifts);  // עדכון ה-Observable
  //   },
  //   error: (error) => {
  //     console.error(error);
  //   }
  // });
     
   } 

   AddToCart(id:number){
  
   
   this.PurchaseSer.createShoppingCart(id).subscribe((data)=>
    {
    
      this.getData(); 
      this.cdr.detectChanges()

    }
 )

   }
  
  //  GetAllPurchase(){///עובד
  //   this.PurchaseSer.GetAllPurchase().subscribe(
  //     )
  //  }
   Buy(id:number,price:number){
    
    this.router.navigate(['Payment/', id,price], {relativeTo: this.activatedRoute})
   
  }
   goToMycart(){
    this.router.navigateByUrl('ShoppingCart');
   }
   
}
