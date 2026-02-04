export interface JobOpening {
    id: number;
    title: string;
    departmentId: number;
    departmentName?: string;
    status: string;
    createdDate: string;
}

export interface Candidate {
    id: number;
    name: string;
    email: string;
    jobOpeningId: number;
    jobTitle?: string;
    status: string;
    appliedDate: string;
}

export interface PerformanceReview {
    id: number;
    employeeId: number;
    employeeName?: string;
    reviewerId: string;
    reviewDate: string;
    rating: number;
    comments: string;
    reviewPeriod: string;
}
