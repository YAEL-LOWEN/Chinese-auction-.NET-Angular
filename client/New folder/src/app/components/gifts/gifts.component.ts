//import { Component } from '@angular/core';
import { GiftFormComponent } from '../gift-form/gift-form.component';
import { EditGiftComponent } from '../edit-gift/edit-gift.component';
import { AddGiftComponent } from '../add-gift/add-gift.component';
import { Component, EventEmitter, Output, inject } from '@angular/core';
///
import { CrudGiftService } from '../../services/crud-gift.service';
import { Gift } from '../../models/gift.model';

// import { Product } from '@/domain/product';//pn
// import { ProductService } from '@/service/productservice';/pn
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { RatingModule } from 'primeng/rating';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'app-gifts',
  standalone: true,
  imports: [GiftFormComponent,EditGiftComponent,AddGiftComponent],
  templateUrl: './gifts.component.html',
  styleUrl: './gifts.component.css'
})
export class GiftsComponent {

// isModeAddOpen:boolean=false
// currentIndex:number=-1
// setCurrent(index:number){
// this.currentIndex=index
// }
// setisModeAddOpen(flag:boolean){
// this.isModeAddOpen=flag
// }


}
