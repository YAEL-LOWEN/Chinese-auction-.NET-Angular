import { Component, inject } from '@angular/core';
import { Donor } from '../../models/donor.model';
import { DonorService } from '../../services/Donor/donor.service';
import { ActivatedRoute, Router } from '@angular/router';
import { MessageService } from 'primeng/api';
import { Gift } from '../../models/gift.model';

@Component({
  selector: 'app-donor-form',
  templateUrl: './donor-form.component.html',
  styleUrl: './donor-form.component.css'
})
export class DonorFormComponent {
  listDonor$: Donor[] = []
  DonorServ: DonorService = inject(DonorService);
  curselect: any = ""
  router: Router = inject(Router);
  activatedRoute: ActivatedRoute = inject(ActivatedRoute);
  showDialogDelete: boolean = false
  myNameGift: string[] = []
  myGift$: Gift[] = []
  showSelect: boolean = false

  constructor(private messageService: MessageService) { }
  expandedRows: { [key: number]: boolean } = {};
  ngOnInit() {
    this.getData();
  }
  getData() {


    this.DonorServ.getAllDonor().subscribe((donors) => {
      this.listDonor$ = donors, console.log("on");
    });
  }

  showSuccess() {
    this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Message Content' });
  }

  showError() {
    this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Message Content' });
  }

  Delete(id: number) {

    this.DonorServ.delete(id).subscribe({
      next: (data) => {
        this.showDialogDelete = data
        if (this.showDialogDelete == true) {
          this.showSuccess()
            this. getData() ;
        }
        else {
          this.showError()
        }
     
        // setTimeout(() => {
        //   this.router.navigateByUrl('Donors');
        // }, 1000)

        this.DonorServ.getAllDonor().subscribe((Donors) => {
          this.listDonor$ = Donors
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

    this.router.navigateByUrl('Donors/add');
    this.DonorServ.getAllDonor().subscribe((Donors) => {
      this.listDonor$ = Donors

    });
  }


  showDialog() {
    this.router.navigate(['Login']);
  }

  hideSelect(event: FocusEvent): void {
    // Check if focus is still on the <select>
    const relatedTarget = event.relatedTarget as HTMLElement;
    if (!relatedTarget || relatedTarget.tagName !== 'SELECT') {
      this.showSelect = false;
    }
  }

  onSearchChange(event: Event) {


    const input = (event.target as HTMLInputElement).value;


    if (this.curselect == "gift") {
      this.DonorServ.GetDonorByGift(input).subscribe((gifts) => {
        this.listDonor$ = []
        this.listDonor$.push(gifts)


      })
    };

    if (this.curselect == "email") {
      this.DonorServ.GetDonorByEmail(input).subscribe((gifts) => {
        this.listDonor$ = []
        this.listDonor$.push(gifts)

      })
    };
    if (this.curselect == "name") {
      this.DonorServ.GetDonorByName(input).subscribe((gifts) => {
        this.listDonor$ = gifts

      })
    };
  }
  getMyGift(id: number) {


    this.DonorServ.GetMyGift(id).subscribe((gifts) => {

      this.myGift$ = gifts
      this.myNameGift = []


      this.myGift$.forEach(element => {

        this.myNameGift.push(element.name)
      });


    })
  }

  handleRowExpand(event: any) {
    const expandedDonor = event.data; // הנתונים של השורה שנפתחה

    const donorId = expandedDonor.id;
    for (let id in this.expandedRows) {
      if (this.expandedRows[id] && Number(id) !== donorId) {
        this.expandedRows[id] = false;
      }
    }


    this.expandedRows[donorId] = true;
    // קריאה לפונקציה שתביא נתונים נוספים מהשרת
    this.getMyGift(expandedDonor.id);
  }

  handleRowCollapse(event: any) {
    const collapsedDonor = event.data; // הנתונים של השורה שנסגרה

  }


}
