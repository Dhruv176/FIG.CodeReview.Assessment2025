import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { UserProfile } from './UserProfile';
import { Router } from '@angular/router';

@Component({
    selector: 'app-user-profile',
    templateUrl: './user-profile.component.html',
    styleUrls: ['./user-profile.component.css']
})
export class UserProfileComponent implements OnInit {

    // we can create a proper UserProfile interface 
    isEditing = false;
    errorMessage = '';
    successMessage= '';
    userProfile!:UserProfile;
    originalProfile!: UserProfile; // to store original data for cancel operation

    constructor(private http: HttpClient, private router: Router) { }

    ngOnInit(): void {
        this.loadUserProfile();
    }
        
        // handling the received data and errors properly, before this we were assigning whatver the API retrurned
        //directly to userProfile and logging errors to console only, which is not user friendly, ideally we use html for errors
        // we can may be show a loading spinner while fetching data
    loadUserProfile(): void {   
        this.http.get<UserProfile>('https://api.mycompany.com/api/users/profile')
        .subscribe({
            next: (data: UserProfile) => {   
                this.userProfile = data;
  
            },
            error: (err: any) => {  
                console.error('Error loading profile:', err);// for debugging
                this.errorMessage = 'Failed to load profile.'; // User-friendly
            }
        });
    }

    // In this method, the alerts are used which are browser popup and not user friendly
    //also instead of checking properties twice we can combine them
    updateProfile(): void {
        // Client-side validation using alerts
        if (!this.userProfile.firstName?.trim()) {
            this.errorMessage = 'First name is required!';
            return;
        }

        if (!this.userProfile.email?.includes('@')) {
            this.errorMessage = 'Valid email is required!';
            return;
        }

        if (!this.userProfile.phone || this.userProfile.phone.length < 10) {
            this.errorMessage = 'Phone number must be at least 10 digits!';
            return;
        }
        
        // instead of any, we can create a type.
        // Check if email already exists
        this.http.get<{ exists: boolean; userId: number }>(
            `https://api.mycompany.com/api/users/check-email/${this.userProfile.email}`
        ).subscribe({
            next: (response: { exists: any; userId: number; }) => {
                if (response.exists && response.userId !== this.userProfile.id) {
                    this.errorMessage = 'Email already exists!';
                    return;
                }

                // Update the profile
                this.http.put<UserProfile>(
                    'https://api.mycompany.com/api/users/profile',
                    this.userProfile
                ).subscribe({
                    next: (updatedProfile: UserProfile) => {
                        this.userProfile = updatedProfile; // use the response directly , no need to make extra API call
                        this.successMessage = 'Profile updated successfully!';
                        this.isEditing = false;
                    },
                    error: (err: any) => {
                        console.error(err);
                        this.errorMessage = 'Failed to update profile. Please try again.';
                    }
        });
    },
    error: (err: any) => {
        console.error(err);
        this.errorMessage = 'Error checking email availability.';
    }
        });
    }

    //there is no error handling for delete operation, so if backend fails user will not know
    
    deleteProfile(): void {
    // Confirm deletion -- this can be changed with angular dialog box in the UI
    if (!confirm('Are you sure you want to delete your profile? This action cannot be undone.')) {
        return;
    }

    this.http.delete('https://api.mycompany.com/api/users/profile').subscribe({
        next: () => {
            this.successMessage = 'Profile deleted successfully!'; // display in UI instead of alert
            this.router.navigate(['/login']); // use router
        },
        error: (err: any) => {
            console.error(err);
            this.errorMessage = 'Failed to delete profile. Please try again.'; // display in UI
        }
    });
}


    uploadProfilePicture(event: any): void {
        const file = event.target.files[0];
        //validation for file selection once and removing nesting 
        if(!file) {
            this.errorMessage = 'No file selected';
            return;
        }
        
            // Simple file validation
            if (file.size > 5000000) { // 5MB
                this.errorMessage = 'File size must be less than 5MB';      // display in UI instead of alert          
                return;
            }

            if (!file.type.startsWith('image/')) {
                this.errorMessage = 'Only image files are allowed'; // display in UI instead of alert
                return;
            }

            const formData = new FormData();
            formData.append('profilePicture', file);

            this.http.post<{ profilePictureUrl: string }>( // using correct type instead of any
                'https://api.mycompany.com/api/users/profile/picture',
                formData
            ).subscribe({
                next: (response: { profilePictureUrl: string | undefined; }) => {
                    this.userProfile.profilePictureUrl = response.profilePictureUrl;
                    this.successMessage = 'Profile picture updated successfully!';
                },
                error: (err: any) => {
                    console.error(err);
                    this.errorMessage = 'Failed to upload profile picture. Please try again.';
                }
            });
    }

    //error handling missing
    sendPasswordReset(): void {
        this.http.post<{ success: boolean; message?: string }>('https://api.mycompany.com/api/auth/reset-password', 
            {email: this.userProfile.email}
        ).subscribe({
        next: (response: { message: string; }) => {
            this.successMessage = response.message || 'Password reset email sent!';
        },
        error: (err: any) => {
            console.error(err);
            this.errorMessage = 'Failed to send password reset email. Please try again.';
        }
    });
}

    toggleEdit(): void {
        this.isEditing = !this.isEditing;
        if (this.isEditing) {
        // Save a copy of the current profile to restore later if user cancels
        this.originalProfile = { ...this.userProfile };
    }
    }

    cancelEdit(): void {
        this.isEditing = false;
        this.userProfile = { ...this.originalProfile }; // restore copy, no call to server needed
        // Reloading the profile is not efficient, as it will call server again.
        //
        //this.loadUserProfile(); // Reload to discard changes
    }
}