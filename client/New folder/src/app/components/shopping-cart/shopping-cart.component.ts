
import { PurchaseService } from '../../services/Purchase/purchase.service';
import { Purchase } from '../../models/purchase.model';
import { GiftPurchase } from '../../models/giftPurchase.model';
import { MessageService } from 'primeng/api';
import { ActivatedRoute, Router } from '@angular/router';
import { ChangeDetectionStrategy, ChangeDetectorRef, Component, inject } from '@angular/core';

@Component({
  selector: 'app-shopping-cart',
  templateUrl: './shopping-cart.component.html',
  styleUrl: './shopping-cart.component.css'
})
export class ShoppingCartComponent {
  constructor(private messageService: MessageService, private cdr: ChangeDetectorRef) { }
  listShoppingCart$:GiftPurchase[]=[];
  PurchaseSer: PurchaseService = inject(PurchaseService);
  
  showDialogDelete: boolean = false
  router: Router = inject(Router); 
  // curpurchase!: Purchase  ;
  activatedRoute: ActivatedRoute = inject(ActivatedRoute);
  ngOnInit(){
    
    this.getData();    
   }
   getData(){
   this.PurchaseSer.GetShoppingCartByUser().subscribe((gifts:GiftPurchase[])=>{ 
           this. listShoppingCart$=gifts
           console.log( this. listShoppingCart$,"111");
           
         }); } 
    

   showSuccess() {
    this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Message Content' });
  }

  showError() {
    this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Message Content' });
  }
   Delete(id:number){
   console.log(id);
   
    this.PurchaseSer.deleteShoppingCart(id).subscribe( {
      next: (data) => { this.showDialogDelete = data
         if (this.showDialogDelete == true) {
          this.messageService.add({ severity: 'success', summary: 'Success', detail: 'The shopping cart has been successfully deleted' });       
          }
          else {
                    this.showError()
          }
  
          // setTimeout(() => {
          //   this.router.navigateByUrl('Gifts');
          // }, 1000)
  
         this.PurchaseSer.GetShoppingCartByUser().subscribe((gifts)=>{ 
              this.listShoppingCart$=gifts
               }); },
  
               error: (error) => {
                  if (error.status === 401||error.status === 403) {
                    this.messageService.add({ severity: 'error', summary: 'Error', detail: 'יש להכנס כמנהל' });
                  }   }
    });}


    updatePlus(gift:GiftPurchase){

   let purchase =new Purchase;
   purchase.amount=gift.amount+1;
   purchase.id=gift.idPurchase
   purchase.userId=0
   purchase.giftId=gift.giftId
   

this.PurchaseSer.updateShoppingCart(purchase).subscribe((massega)=>{
this.getData()
})}

    
    updateMinus(gift:GiftPurchase){
      let purchase =new Purchase;
      purchase.amount=gift.amount-1;
      purchase.id=gift.idPurchase
      purchase.userId=0
      purchase.giftId=gift.giftId
     this.PurchaseSer.updateShoppingCart(purchase).subscribe((massega)=>{
      this.getData()
   })
}
Buy(id:number,price:number,amount:number,ShoppingCartId:number){
  console.log(id,"id",price,"price");
  
  // this.PurchaseSer. createPurchas(id,this.amount).subscribe()
  this.router.navigate(['Payment/', id,price,amount,ShoppingCartId], {relativeTo: this.activatedRoute})
  // this.router.navigate(['payment/', id,price], {relativeTo: this.activatedRoute}) 
}
}
