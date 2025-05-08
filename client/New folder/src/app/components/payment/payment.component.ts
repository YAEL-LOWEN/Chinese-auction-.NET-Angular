import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

import { FormBuilder, FormGroup, FormsModule, Validators } from '@angular/forms';
import { CalendarModule } from 'primeng/calendar';
import { MessageService } from 'primeng/api';
import { PurchaseService } from '../../services/Purchase/purchase.service';
import { GiftPurchase } from '../../models/giftPurchase.model';
@Component({
  selector: 'app-payment',
  templateUrl: './payment.component.html',
  styleUrl: './payment.component.css'
})
export class PaymentComponent {
  
  paymentForm: FormGroup;
  date: Date[] | undefined;
  router: Router = inject(Router);
  activatedRoute: ActivatedRoute = inject(ActivatedRoute);
  PurchaseSer: PurchaseService = inject(PurchaseService);
  listPurchase$!:GiftPurchase[]
  currentGiftId: number = -1
  totalPrice:number=0;
  ShoppingCartId:number=0
  amount:number=1;
  showDialogDelete: boolean = false
  responsiveOptions: any[] | undefined;
  selectedCardType: string | null = null;

  constructor(private messageService: MessageService,private fb: FormBuilder){ 
     this.paymentForm = this.fb.group({
      cardNumber: ['', [Validators.required, Validators.pattern('^[0-9]{4}-[0-9]{4}-[0-9]{4}-[0-9]{4}$')]],
      expirationDate: ['', Validators.required],
      cvv: ['', [Validators.required, Validators.pattern('^[0-9]{3}$')]],
    });}


 

  ngOnInit() {
    console.log("ngOnInit");
   this.activatedRoute.params.subscribe((params) => {
      if (params['id'] && +params['id'] > 0) {
        this.currentGiftId = +params['id']; // המרה למספר
       
        console.log("log1");
      }
      if (params['price'] && +params['price'] > 0) {
        this.totalPrice = +params['price']; // המרה למספר
        console.log("log1");
        
       
      }
      if (params['amount'] && +params['amount'] > 0) {
        this.amount = +params['amount']; // המרה למספר
       
        
       
      }
      if (params['ShoppingCartId'] && +params['ShoppingCartId'] > 0) {
        this.ShoppingCartId = +params['ShoppingCartId']; // המרה למספר
        console.log("log1");
      }  
        if(this.ShoppingCartId!=0){///קונה מהסל רגיל
      this.totalPrice=this.totalPrice*this.amount
    } 
         if(this.currentGiftId==-1){///יקונה את כל הסל
this.PurchaseSer.GetShoppingCartByUser().subscribe((data)=>{ 
  this. listPurchase$=data;
  this.listPurchase$.forEach(element => {
  this.totalPrice = this.totalPrice+(element.price*element.amount)
});console.log(this.totalPrice);
})}
    }); 


    this.responsiveOptions = [
      {
          breakpoint: '1199px',
          numVisible: 1,
          numScroll: 1
      },
      {
          breakpoint: '991px',
          numVisible: 2,
          numScroll: 1
      },
      {
          breakpoint: '767px',
          numVisible: 1,
          numScroll: 1
      }
  ];
    }


  showSuccess() {
    this.messageService.add({ severity: 'success', summary: 'Success', detail: 'התשלום בוצע בהצלחה' });
  }
  showError() {
    this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Message Content' });
  }
  cancel(){
    // this.isAddModeChange.emit(false);
    this.router.navigateByUrl('Products');
  }
pay(){
  if (this.paymentForm.valid) {
  if(this.currentGiftId==-1){//כל הסל
 this.perfectPay()
} else
  if(this.ShoppingCartId==0){//רכישה מהמוצרים
    this.SimplePay()
  }

 


else// מהסל רכישה רגילה
this.payDelete()  
}}

payDelete(){
  
 this.PurchaseSer.createPurchase(this.currentGiftId,this.amount).subscribe({
  next: (data) =>{
    this.showSuccess()
    this.Delete(this.ShoppingCartId)
setTimeout(() => {
  this.router.navigateByUrl('Products');
}, 2000)
},

error: (error) => {
                if (error.status === 200) {
                  this.showSuccess()
                  this.Delete(this.ShoppingCartId)
                  setTimeout(() => {
                    this.router.navigateByUrl('Products');
                  }, 2000)

}
else
this.showError()
 }})}

 SimplePay(){
  
  this.PurchaseSer.createPurchase(this.currentGiftId,this.amount).subscribe({
   next: (data) =>{
     this.showSuccess()
      setTimeout(() => {
   this.router.navigateByUrl('Products');
 }, 2000)
 },
 
 error: (error) => {
                 if (error.status === 200) {
                   this.showSuccess()
                     setTimeout(() => {
                     this.router.navigateByUrl('Products');
                   }, 2000)
 
 }
 else
 this.showError()
  }})}
 
  perfectPay(){
 
    
    this.PurchaseSer.Purchese().subscribe({
      next: (data) =>{
        this.showSuccess()
        setTimeout(() => {
        this.router.navigateByUrl('Products');
      }, 2000)
      },
      error: (error) => {
        if (error.status === 401) {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'לא מורשה' });
      }
      
    }

    }


    )
  }

 

 
  
 Delete(id:number){
  console.log(id);
  
   this.PurchaseSer.deleteShoppingCart(id).subscribe( {
     next: (data) => { this.showDialogDelete = data
        if (this.showDialogDelete == true) {
                    this.showSuccess()
         }
         else {
                   this.showError()
         }
 
         setTimeout(() => {
           this.router.navigateByUrl('Gifts');
         }, 1000)
 
         },
               error: (error) => {
                 if (error.status === 401||error.status === 403) {
                   this.messageService.add({ severity: 'error', summary: 'Error', detail: 'יש להכנס כמנהל' });
                 }   }
   });}



   paymentRequest = {
    apiVersion: 2,
    apiVersionMinor: 0,
    allowedPaymentMethods: [
      {
        type: 'CARD',
        parameters: {
          allowedAuthMethods: ['PAN_ONLY', 'CRYPTOGRAM_3DS'],
          allowedCardNetworks: ['MASTERCARD', 'VISA'],
        },
        tokenizationSpecification: {
          type: 'PAYMENT_GATEWAY',
          parameters: {
            gateway: 'example',
            gatewayMerchantId: 'exampleGatewayMerchantId',
          },
        },
      },
    ],
    merchantInfo: {
      merchantId: '12345678901234567890',
      merchantName: 'Example Merchant',
    },
    transactionInfo: {
      totalPriceStatus: 'FINAL',
      totalPriceLabel: 'Total',
      totalPrice: '100.00',
      currencyCode: 'USD',
      countryCode: 'US',
    },
  };

  onLoadPaymentData(event: any) {
    console.log('Payment data loaded:', event.detail);
  }


 payWithGoogle()
  {

  }

  payWithPayPal()
  {

  }
  selectCardType(type:string)
  {

  }

}
