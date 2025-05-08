import { CommonModule, NgFor } from '@angular/common';
import { Component, inject, output } from '@angular/core';
import { FormControl, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Gift } from '../../models/gift.model';
import { CrudGiftService } from '../../services/crud-gift.service';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

import { DropdownModule } from 'primeng/dropdown';


import { ButtonModule } from 'primeng/button';
import { Category } from '../../models/category.model';
import { DonorService } from '../../services/Donor/donor.service';

import { FileUploadModule } from 'primeng/fileupload'
@Component({
  selector: 'app-add-gift',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule, FormsModule, NgFor, ToastModule, DropdownModule, ButtonModule,FileUploadModule],
  templateUrl: './add-gift.component.html',
  styleUrl: './add-gift.component.css'
})
export class AddGiftComponent {

  listGift$: Gift[] = []
  CrudGiftServ: CrudGiftService = inject(CrudGiftService);
  router: Router = inject(Router);
  activatedRoute: ActivatedRoute = inject(ActivatedRoute);
  isAddModeChange = output<boolean>();
  frmGift: FormGroup;
  donorService: DonorService = inject(DonorService);
  srvGifts: CrudGiftService = inject(CrudGiftService);
  DonorList$: any[] = []
  showDialogAdd: boolean = false
  CategoryList$!: any[]
  previewUrl: string | ArrayBuffer | null = null;  // משתנה לשמירת URL של תצוגה מקדימה של התמונה
  uploadedImages: string | ArrayBuffer | null = null;
  selectedFileName :string="";
  constructor(private messageService: MessageService) {
    this.frmGift = new FormGroup({
      name: new FormControl('', [Validators.required]),
      image: new FormControl('', []),
   
      donorName: new FormControl('', [Validators.required]),
      price: new FormControl(50, [Validators.required, Validators.min(50), Validators.max(550),]),
      categoryName: new FormControl('', [Validators.required])
    }, {})
  }

  ngOnInit() {

    this.donorService.getAllDonor().subscribe((data) => {
      this.DonorList$ = data

      this.DonorList$ = this.DonorList$.map(donor => ({ name: donor.fullName }));
    })

    this.srvGifts.getAllCategory().subscribe((data) => {
      this.CategoryList$ = data
      this.CategoryList$ = this.CategoryList$.map(category => ({ name: category.name }))
    })


    this.CrudGiftServ.getAllGift().subscribe((gifts) => { this.listGift$ = gifts })
  }

  showSuccess() {
    this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Message Content' });
  }
  showError() {
    this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Message Content' });
  }


  save() {

    let gift: Gift = new Gift();
    gift.name = this.frmGift.controls['name'].value;
  
    gift.image = this.selectedFileName || ''; 
    gift.donorName = this.frmGift.controls['donorName'].value?.name || this.frmGift.controls['donorName'].value
    gift.price = this.frmGift.controls['price'].value
    gift.categoryName = this.frmGift.controls['categoryName'].value?.name || this.frmGift.controls['categoryName'].value
    if (this.listGift$.find(Gift => Gift.name == gift.name)) {
      alert("יש כבר מתנה בעלת שם זהה")
      return
    }
    this.srvGifts.add(gift).subscribe({
      next: (data) => {
        this.showDialogAdd = data

        if (this.showDialogAdd == true) {


          this.showSuccess()
        }
        else {

          this.showError()
        }
        setTimeout(() => {
          this.router.navigateByUrl('Gifts');
        }, 1500)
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


  onFileSelect(event: any) {
    const file = event.files[0];  // קובץ שנבחר
    
      // שמירה על שם הקובץ בלבד
   
  
      // הצגת תצוגה מקדימה של התמונה
      const reader = new FileReader();
    if (file) {
      this.selectedFileName = file.name;
      // הצגת תצוגה מקדימה של התמונה
      const reader = new FileReader();
      reader.onload = () => {
        this.previewUrl = reader.result;  // שמירה על ה-URL של התמונה
      };
      reader.readAsDataURL(file);  // קריאת התמונה כ-Data URL
  
      // אם תרצה לשמור את הקובץ עצמו (ולא רק את תצוגת ה-preview)
      // במקרה כזה תוכל לשלוח אותו לשרת.
    }
  }
  
  // פונקציה על מנת לשלוח את הקובץ לשרת (היא יכולה להתאים גם לאירוע upload של PrimeNG)
  onBasicUploadAuto(event: any) {
    // שמירה על התמונה שהועלתה או עיבוד נוסף
    this.uploadedImages = event.files[0]?.objectURL; 
    
  
  }
  

}
