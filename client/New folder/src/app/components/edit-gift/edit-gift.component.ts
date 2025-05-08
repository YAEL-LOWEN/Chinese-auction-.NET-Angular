
import { ChangeDetectionStrategy, Component, Input, Output, inject, output } from '@angular/core';

import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Gift } from '../../models/gift.model';

import { CrudGiftService } from '../../services/crud-gift.service';
import { CommonModule, NgFor } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';
import { DropdownModule } from 'primeng/dropdown';


import { ButtonModule } from 'primeng/button';
import { DonorService } from '../../services/Donor/donor.service';
@Component({
  selector: 'app-edit-gift',
  standalone: true,
  imports: [FormsModule, CommonModule, ToastModule, ButtonModule, DropdownModule, ReactiveFormsModule, NgFor],
  templateUrl: './edit-gift.component.html',
  styleUrl: './edit-gift.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,///
})


export class EditGiftComponent {

  activatedRoute: ActivatedRoute = inject(ActivatedRoute);
  donorService: DonorService = inject(DonorService);
  srvGifts: CrudGiftService = inject(CrudGiftService);
  currentGiftId: number = -1
  selectedGift!: Gift
  gift = new Gift();
  router: Router = inject(Router);
  DonorListEdit$!: string[]
  showDialog: boolean = false
  CategoryList$!: string[]
  constructor(private messageService: MessageService) { }

  ngOnInit() {
    this.donorService.getAllDonor().subscribe((data) => {
      this.DonorListEdit$ = data.map((donor) => (donor.fullName));
    })

    this.srvGifts.getAllCategory().subscribe((data) => {
      this.CategoryList$ = data.map((category) => (category.name))

    })

    this.activatedRoute.params.subscribe((params) => {
      if (params['id'] && +params['id'] > 0) {
        this.currentGiftId = +params['id'];
        this.getData();
      }
    });

  }

  getData() {
    var x = this.srvGifts.getById(this.currentGiftId).subscribe((g: Gift) => this.selectedGift = g)
  }

  showSuccess() {
    this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Message Content' });
  }

  showError() {
    this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Message Content' });
  }

  async save() {

    this.srvGifts.update(this.selectedGift).subscribe({
      next: (data) => {

        this.showDialog = data
        if (this.showDialog == true) {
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
        if (error.status === 401 || error.status === 403) {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'יש להכנס כמנהל' });
        }
      }
    });
  }

  cancel() {

    this.router.navigateByUrl('Gifts');
  }
}





