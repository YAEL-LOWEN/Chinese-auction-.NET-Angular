import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { GiftFormComponent } from './components/gift-form/gift-form.component';
import { EditGiftComponent } from './components/edit-gift/edit-gift.component';
import { AddGiftComponent } from './components/add-gift/add-gift.component';
import { GiftsComponent } from './components/gifts/gifts.component';
import { LoginComponent } from './components/login/login.component';
import { RegisterComponent } from './components/register/register.component';
import { DonorFormComponent } from './components/donor-form/donor-form.component';
import { AddDonorComponent } from './components/add-donor/add-donor.component';
import { EditDonorComponent } from './components/edit-donor/edit-donor.component';
import { ProductsComponent } from './components/products/products.component';
import { PaymentComponent } from './components/payment/payment.component';
import { ShoppingCartComponent } from './components/shopping-cart/shopping-cart.component';

const routes: Routes = [{path: '', redirectTo:'Login', pathMatch:'full'},
  {path: 'Gifts', component:GiftFormComponent},
     
      {path:'Gifts/edit/:id', component:EditGiftComponent} , 
      {path:'Donors/edit/:id', component:EditDonorComponent} , 
 {path: 'Login', component: LoginComponent},
   {path: 'Gifts/add', component:AddGiftComponent},
   {path: 'Donors/add', component:AddDonorComponent},
   {path: 'Donors', component:DonorFormComponent},
   {path: 'Products', component:ProductsComponent},
   {path: 'ShoppingCart', component:ShoppingCartComponent},
  {path: 'Products/Payment/:id/:price', component:PaymentComponent},
     {path: 'ShoppingCart/Payment/:id/:price/:amount/:ShoppingCartId', component:PaymentComponent},
   {path: 'Register', component:RegisterComponent
   }];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {


  
 
 }
