import { ChangeDetectorRef, Component, EventEmitter, Output, inject } from '@angular/core';
import { CrudGiftService } from '../../services/crud-gift.service';
import { Gift } from '../../models/gift.model';

// import { Product } from '@/domain/product';//pn
// import { ProductService } from '@/service/productservice';/pn
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { RatingModule } from 'primeng/rating';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';
import { ActivatedRoute, Router } from '@angular/router';
import { window } from 'rxjs';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { FormsModule } from '@angular/forms';
import { PurchaseService } from '../../services/Purchase/purchase.service';
import { Login } from '../../models/login.model';
import { Register } from '../../models/register';
import { WinnerDetalis } from '../../models/winnerDetalis.model';
import { DialogModule } from 'primeng/dialog';


@Component({
  selector: 'app-gift-form',
  standalone: true,
  imports: [TableModule, TagModule, RatingModule, ButtonModule, CommonModule, ToastModule, FormsModule, DialogModule],

  templateUrl: './gift-form.component.html',
  styleUrl: './gift-form.component.css'
})





export class GiftFormComponent {

  listGift$: Gift[] = []
  CrudGiftServ: CrudGiftService = inject(CrudGiftService);
  router: Router = inject(Router);
  activatedRoute: ActivatedRoute = inject(ActivatedRoute);
  PurchaseSer: PurchaseService = inject(PurchaseService);
  showDialogDelete: boolean = false
  @Output() idChange = new EventEmitter<number>();
  curselect: any = ""
  constructor(private messageService: MessageService) { }
  expandedRows: { [key: number]: boolean } = {};
  // NamePurchase:string[]=[] //myNameGift:string[]=[]
  dialogVisible: boolean = false;
  listpurchase$!: Register[]//myGift
  listWinner$: WinnerDetalis[] = []
  showSelect: any = false
  ngOnInit() {

    this.getWinner();
    this.getData();
  }
getWinner(){
   this.PurchaseSer.getWinnerDetalis().subscribe((Winner) => {
      this.listWinner$ = Winner
      console.log(this.listWinner$);

    })
}
  getData() {
    this.curselect = ""
    this.CrudGiftServ.getAllGift().subscribe({

      next: (gifts) => {
        this.listGift$ = gifts
      },
      error: (error) => {
        if (error.status === 401) {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: '  אינך רשאי לצפות בדף זה בבקשה הכנס כמנהל ' });

          setTimeout(() => {
            this.router.navigate(['Login']);
          }, 1000)
        }

      }
    })
  }


  handleRowExpand(event: any) {
    const expandedDonor = event.data; // הנתונים של השורה שנפתחה
    console.log('Row Expanded:', expandedDonor);
    const donorId = expandedDonor.id;
    for (let id in this.expandedRows) {
      if (this.expandedRows[id] && Number(id) !== donorId) {
        this.expandedRows[id] = false;
      }
    }


    this.expandedRows[donorId] = true;
    // דוגמה: קריאה לפונקציה שתביא נתונים נוספים מהשרת
    this.getMyPurchase(expandedDonor.id);
  }

  handleRowCollapse(event: any) {
    const collapsedDonor = event.data; // הנתונים של השורה שנסגרה
    console.log('Row Collapsed:', collapsedDonor);
  }

  getMyPurchase(id: number) {

    this.PurchaseSer.PurchaseDetails(id).subscribe((Details) => {
      this.listpurchase$ = Details
      console.log(" this.listpurchase$", this.listpurchase$);


    })
  }

  showSuccess() {
    this.messageService.add({ severity: 'success', summary: 'Success', detail: '' });
  }

  showError() {
    this.messageService.add({ severity: 'error', summary: 'Error', detail: '' });
  }
  Raffle() {
    this.PurchaseSer.raffle().subscribe( ()=>{
      this.getWinner();
    }
      
  )
  }
  Delete(id: number) {

    this.CrudGiftServ.delete(id).subscribe({
      next: (data) => {
        this.showDialogDelete = data
        if (this.showDialogDelete == true) {
          this.showSuccess()
        }
        else {
          this.showError()
        }

        setTimeout(() => {
          this.router.navigateByUrl('Gifts');
        }, 1000)

        this.CrudGiftServ.getAllGift().subscribe((gifts) => {
          this.listGift$ = gifts
        });
      },

      error: (error) => {
        if (error.status === 401 || error.status === 403) {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'יש להכנס כמנהל' });
        }
      }
    });
  }

  openEdit(id: number) {
    this.router.navigate(['edit/', id], { relativeTo: this.activatedRoute })
  }

  openNew() {

    this.router.navigateByUrl('Gifts/add');
    this.CrudGiftServ.getAllGift().subscribe((gifts) => {
      this.listGift$ = gifts

    });
  }


  showDialog() {
    this.router.navigate(['Login']);
  }

  showDialogWinner() {
    this.dialogVisible = true;
  }

  onSearchChange(event: Event) {


    const input = (event.target as HTMLInputElement).value;


    if (this.curselect == "Donor") {
      this.CrudGiftServ.GetByDonorName(input).subscribe((gifts) => {
        this.listGift$ = gifts


      })
    };

    if (this.curselect == "Gift") {
      this.CrudGiftServ.GetByName(input).subscribe((gifts) => {
        this.listGift$ = gifts
        console.log("Gift");
      })
    };
    if (this.curselect == "NumBuyer") {
      this.CrudGiftServ.GetByNumBuyer(Number(input)).subscribe((gifts) => {
        this.listGift$ = gifts
        console.log("NumBuyer");
      })
    };
  }

  sortByNumBuyer() {
    this.PurchaseSer.sortByNumBuyer().subscribe((gift) => {
      this.listGift$ = []
      console.log(typeof (gift));
      gift.forEach(element => {
        this.listGift$.push(element.gift)
      });


      console.log(this.listGift$);
    })
  }


  hideSelect(event: FocusEvent): void {
    // Check if focus is still on the <select>
    const relatedTarget = event.relatedTarget as HTMLElement;
    if (!relatedTarget || relatedTarget.tagName !== 'SELECT') {
      this.showSelect = false;
    }
  }
}




