import { Component, ChangeDetectionStrategy, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzRadioModule } from 'ng-zorro-antd/radio';
import { NzSegmentedModule } from 'ng-zorro-antd/segmented';
import type { EChartsOption } from 'echarts';

import { EchartsComponent } from '../../shared/components/echarts/echarts.component';
import {
  PageContainerComponent,
  PageHeaderComponent,
  BaseStatisticComponent,
} from '@shared/components';

interface StatCard {
  title: string;
  data: number;
  icon: string;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    NzCardModule,
    NzButtonModule,
    NzIconModule,
    NzRadioModule,
    NzSegmentedModule,
    EchartsComponent,
    PageContainerComponent,
    PageHeaderComponent,
    BaseStatisticComponent,
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent {
  readonly period = signal<'week' | 'month' | 'year'>('week');
  readonly pieChannel = signal('Tất cả kênh');
  readonly pieChannelOptions = ['Tất cả kênh', 'Online', 'Cửa hàng'];

  readonly breadcrumbs = [
    { label: 'Trang chủ', icon: 'home' },
  ];

  readonly cards: StatCard[] = [
    { title: 'Lượt truy cập mới', data: 102400, icon: 'user' },
    { title: 'Tin nhắn', data: 81212, icon: 'message' },
    { title: 'Mua hàng', data: 9280, icon: 'dollar' },
    { title: 'Đơn hàng', data: 13600, icon: 'shopping-cart' },
  ];

  readonly lineOption = computed<EChartsOption>(() => {
    const period = this.period();
    const labels =
      period === 'week'
        ? ['T2', 'T3', 'T4', 'T5', 'T6', 'T7', 'CN']
        : period === 'month'
          ? Array.from({ length: 12 }, (_, i) => `${i + 1}`)
          : ['T1', 'T2', 'T3', 'T4', 'T5', 'T6', 'T7', 'T8', 'T9', 'T10', 'T11', 'T12'];

    const data =
      period === 'week'
        ? [420, 532, 401, 634, 790, 630, 520]
        : period === 'month'
          ? [320, 402, 501, 534, 690, 730, 620, 720, 801, 834, 790, 930]
          : [2200, 2800, 3100, 2900, 3500, 4100, 3800, 4200, 4600, 4300, 4800, 5200];

    return {
      tooltip: { trigger: 'axis', axisPointer: { type: 'cross' } },
      grid: { left: 40, right: 20, top: 20, bottom: 30 },
      xAxis: { type: 'category', data: labels, boundaryGap: false },
      yAxis: { type: 'value', splitLine: { lineStyle: { type: 'dashed' } } },
      series: [
        {
          type: 'line',
          smooth: true,
          data,
          areaStyle: { color: 'rgba(22, 119, 255, 0.12)' },
          lineStyle: { color: '#1677ff', width: 2 },
          itemStyle: { color: '#1677ff' },
        },
      ],
    };
  });

  readonly barOption: EChartsOption = {
    tooltip: {},
    grid: { left: 40, right: 16, top: 24, bottom: 32 },
    xAxis: {
      type: 'category',
      data: ['Truy cập trực tiếp', 'Email marketing', 'Liên kết', 'Video quảng cáo'],
      axisLabel: { interval: 0, fontSize: 11 },
    },
    yAxis: { type: 'value', splitLine: { lineStyle: { type: 'dashed' } } },
    series: [
      {
        type: 'bar',
        barWidth: '40%',
        data: [
          { value: 335, itemStyle: { color: '#1677ff', borderRadius: [4, 4, 0, 0] } },
          { value: 310, itemStyle: { color: '#69b1ff', borderRadius: [4, 4, 0, 0] } },
          { value: 234, itemStyle: { color: '#91caff', borderRadius: [4, 4, 0, 0] } },
          { value: 135, itemStyle: { color: '#bae0ff', borderRadius: [4, 4, 0, 0] } },
        ],
      },
    ],
  };

  readonly pieOption = computed<EChartsOption>(() => ({
    tooltip: { trigger: 'item', formatter: '{a} <br/>{b}: {c} ({d}%)' },
    legend: { orient: 'vertical', left: 'left', top: 'middle' },
    series: [
      {
        name: 'Tỷ lệ danh mục',
        type: 'pie',
        radius: '55%',
        center: ['58%', '50%'],
        data: [
          { value: 48, name: 'Điện tử' },
          { value: 32, name: 'Đồ gia dụng' },
          { value: 28, name: 'Thời trang' },
          { value: 22, name: 'Thực phẩm' },
          { value: 18, name: 'Làm đẹp' },
        ],
      },
    ],
  }));

  formatNumber(n: number): string {
    return n.toLocaleString('en-US');
  }

  onPeriodChange(value: string | number): void {
    this.period.set(value as 'week' | 'month' | 'year');
  }

  onPieChannelChange(value: string | number): void {
    this.pieChannel.set(String(value));
  }
}
