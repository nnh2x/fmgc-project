import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import {
  BaseButtonComponent,
  BaseDrawerComponent,
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
} from '@shared/components';
import { CampaignStore } from '../../store/campaign.store';
import { Campaign } from '../../models/campaign.model';

@Component({
  selector: 'app-campaign-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    NzFormModule,
    NzInputModule,
    NzInputNumberModule,
    BaseTableComponent,
    BaseButtonComponent,
    BaseDrawerComponent,
    PageContainerComponent,
    PageHeaderComponent,
  ],
  templateUrl: './campaign-list.component.html',
})
export class CampaignListComponent implements OnInit {
  readonly store = inject(CampaignStore);
  private readonly fb = inject(FormBuilder);

  readonly drawerOpen = signal(false);

  readonly columns = signal<BaseTableColumn<Campaign>[]>([
    { key: 'code', title: 'Code', dataIndex: 'code', width: 120 },
    { key: 'name', title: 'Name', dataIndex: 'name' },
    { key: 'brand', title: 'Brand', dataIndex: 'brand', width: 120 },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 },
    { key: 'budget', title: 'Budget', dataIndex: 'budget', width: 120 },
    { key: 'spent', title: 'Spent', dataIndex: 'spent', width: 120 }
  ]);

  readonly form = this.fb.nonNullable.group({
    code: ['', [Validators.required]],
    name: ['', [Validators.required]],
    brand: [''],
    budget: [10000000, [Validators.required]],
    objective: ['']
  });

  ngOnInit(): void {
    this.store.load();
  }

  openCreate(): void {
    this.form.reset();
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const v = this.form.getRawValue();
    this.store.create({
      code: v.code,
      name: v.name,
      brand: v.brand || null,
      objective: v.objective || null,
      budget: Number(v.budget),
      startDateUtc: new Date().toISOString(),
      endDateUtc: new Date(Date.now() + 30 * 86400000).toISOString(),
    } as never);
    this.drawerOpen.set(false);
  }
}
