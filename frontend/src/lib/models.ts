
export type Id = number;

// Location
export interface Location {
  id: Id;
  address?: string;
  city?: string;
  country?: string;
  postalCode?: string;
  createdAt?: string;
}

// Workspace Type
export interface WorkspaceType {
  id: Id;
  name: string;
  description?: string;
}

// Workspace
export interface Workspace {
  id: Id;
  name?: string;
  description?: string;
  locationId?: Id;
  workspaceTypeId?: Id;
}

// Customer
export interface Customer {
  id: Id;
  fullName: string;
  email: string;
}

export interface CreateCustomerRequest {
  fullName: string;
  email: string;
}

// Payment
export interface Payment {
  id: Id;
  amount: number;
  status: string;
  paymentMethod: string;
  reservationId: Id;
}

export interface CreatePaymentRequest {
  amount: number;
  status?: string;
  paymentMethod: string;
  reservationId: Id;
}

// Reservation
export interface Reservation {
  id: Id;
  workspaceId?: Id;
  customerId?: Id;
  startTime?: string;
  endTime?: string;
  status?: string;
}

// Admin
export interface AdminResponse {
  id: Id;
  fullName: string;
  email: string;
  roleLevel: string;
}

export interface CreateAdminRequest {
  fullName: string;
  email: string;
  roleLevel?: string;
}

// Person
export interface CreatePersonRequest {
  fullName: string;
  email: string;
  phone: string;
}
