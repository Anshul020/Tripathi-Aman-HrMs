import { Component, OnInit } from '@angular/core';
import { AnalyticsService, DashboardStats } from '../../core/services/analytics.service';
import { ChartConfiguration } from 'chart.js';

@Component({
    selector: 'app-dashboard',
    templateUrl: './dashboard.component.html',
    styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
    stats?: DashboardStats;

    public barChartLegend = true;
    public barChartPlugins = [];

    public barChartData: ChartConfiguration<'bar'>['data'] = {
        labels: ['Eng', 'HR', 'Sales', 'Mkt'],
        datasets: [
            { data: [65, 59, 80, 81], label: 'Active Employees' },
            { data: [28, 48, 40, 19], label: 'New Hires' }
        ]
    };

    public barChartOptions: ChartConfiguration<'bar'>['options'] = {
        responsive: true,
    };

    constructor(private analyticsService: AnalyticsService) { }

    ngOnInit() {
        this.analyticsService.getDashboardStats().subscribe(data => this.stats = data);
    }
}
