// In this , is lastname, phone and profilePictureUrl optional ??
export interface UserProfile {
    id: number;
    firstName: string;
    lastName?: string;
    email: string;
    phone?: string;
    profilePictureUrl?: string;
}
