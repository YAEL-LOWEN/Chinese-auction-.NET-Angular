import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing.module';


import {NoopAnimationsModule} from '@angular/platform-browser/animations'
import { ImportsModule } from './imports';  
import { GiftsComponent } from './components/gifts/gifts.component';
import { GiftFormComponent } from './components/gift-form/gift-form.component';
import { AddGiftComponent } from './components/add-gift/add-gift.component';
import { EditGiftComponent } from './components/edit-gift/edit-gift.component';
import { AppComponent } from './app.component';

import { RegisterComponent } from './components/register/register.component';
import { LoginComponent } from './components/login/login.component';
import { RouterOutlet } from '@angular/router';
import { DonorFormComponent } from './components/donor-form/donor-form.component';
import { AddDonorComponent } from './components/add-donor/add-donor.component';
import { EditDonorComponent } from './components/edit-donor/edit-donor.component';
import { ProductsComponent } from './components/products/products.component';
import { PaymentComponent } from './components/payment/payment.component';
import { ShoppingCartComponent } from './components/shopping-cart/shopping-cart.component';

// import { DropdownModule } from 'primeng/dropdown';

@NgModule({
  declarations: [
   
    AppComponent,
     RegisterComponent,
   LoginComponent,
   DonorFormComponent,
   AddDonorComponent,
   EditDonorComponent,
   ProductsComponent,
   PaymentComponent,
   ShoppingCartComponent,
  ],
  imports: [
 AddGiftComponent,
 EditGiftComponent,
 GiftFormComponent,
 GiftsComponent,
    BrowserModule,
    AppRoutingModule,
    ImportsModule,
    RouterOutlet ,////+
   
        // DropdownModule,
    NoopAnimationsModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
