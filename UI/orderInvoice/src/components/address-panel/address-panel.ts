import { Component, inject, Input, input, signal,ChangeDetectionStrategy } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { Address } from '../../model/order/address';
import { DropDownValues } from '../../model/misc/dropDownValues';

import { StateService } from '../../services/order/state-service';

import { FieldsetModule } from 'primeng/fieldset';
import { SelectModule } from 'primeng/select';
import { InputTextModule } from 'primeng/inputtext';
import { InputMaskModule } from 'primeng/inputmask';
import { LabelModule } from 'primeng/label';


@Component({
  selector: 'address-panel',
  imports: [FormsModule,
    FieldsetModule,
    SelectModule,
    InputTextModule,
    InputMaskModule,
    LabelModule
  ],
  providers:[StateService],
  styleUrl: './address-panel.css',
  templateUrl: './address-panel.html',
  changeDetection: ChangeDetectionStrategy.Eager,
})
export class AddressPanel  {
   @Input('Header') headingTest: string = "";
   @Input('AddressData')data:Address = new Address();

  readonly isHidden = input(false);
  readonly isReadOnly = input(false);
  private stateService:StateService = inject(StateService);

  public states = signal<DropDownValues[]>([]);

  constructor() {
    this.stateService.getStates().subscribe((results: DropDownValues[]) => this.states.set(results));
  }

}
