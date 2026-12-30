import {
  Component,
  ChangeDetectionStrategy,
  ElementRef,
  input,
  effect,
  inject,
  OnDestroy,
  afterNextRender,
} from '@angular/core';
import type { EChartsOption, ECharts } from 'echarts';
import * as echarts from 'echarts';

@Component({
  selector: 'app-echarts',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: '',
  styleUrl: './echarts.component.scss',
  host: {
    class: 'block w-full',
  },
})
export class EchartsComponent implements OnDestroy {
  private readonly el = inject(ElementRef<HTMLElement>);
  private chart: ECharts | null = null;
  private resizeObserver: ResizeObserver | null = null;

  readonly option = input.required<EChartsOption>();
  readonly height = input<string>('320px');

  constructor() {
    afterNextRender(() => {
      const host = this.el.nativeElement;
      host.style.height = this.height();
      this.chart = echarts.init(host);
      this.chart.setOption(this.option());

      this.resizeObserver = new ResizeObserver(() => {
        this.chart?.resize();
      });
      this.resizeObserver.observe(host);
    });

    effect(() => {
      const opt = this.option();
      if (this.chart) {
        this.chart.setOption(opt, true);
      }
    });
  }

  ngOnDestroy(): void {
    this.resizeObserver?.disconnect();
    this.chart?.dispose();
    this.chart = null;
  }
}
