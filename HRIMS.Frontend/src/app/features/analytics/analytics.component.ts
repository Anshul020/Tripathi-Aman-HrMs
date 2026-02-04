import { Component, OnInit } from '@angular/core';
import { AnalyticsService, DashboardStats } from '../../core/services/analytics.service';
import { ChartConfiguration, ChartData, ChartType } from 'chart.js';

@Component({
    selector: 'app-analytics',
    templateUrl: './analytics.component.html',
    styleUrls: ['./analytics.component.css']
})
export class AnalyticsComponent implements OnInit {
    stats?: DashboardStats;

    // Attrition Chart
    public lineChartData: ChartConfiguration['data'] = {
        datasets: [
            {
                data: [1.2, 1.5, 1.4, 2.1, 1.8, 2.4],
                label: 'Attrition Rate (%)',
                fill: 'origin',
            }
        ],
        labels: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun']
    };
    public lineChartOptions: ChartConfiguration['options'] = { responsive: true };

    // Department Pie Chart
    public pieChartData: ChartData<'pie', number[], string | string[]> = {
        labels: ['Engineering', 'HR', 'Sales', 'Marketing'],
        datasets: [{
            data: [45, 12, 25, 18]
        }]
    };
    public pieChartType: ChartType = 'pie';

    constructor(private analyticsService: AnalyticsService) { }

    ngOnInit() {
        this.analyticsService.getDashboardStats().subscribe(data => this.stats = data);
    }
}
