export interface Employee {
    id: number;
    fullName: string;
    email: string;
    phone: string;
    departmentId: number;
    departmentName?: string;
    role: string;
    dateOfJoining: string;
    salary: number;
    status: string;
}

export interface Department {
    id: number;
    name: string;
}
