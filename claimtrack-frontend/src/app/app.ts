
import { Component, signal, OnInit } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { ClaimService } from './services/claim.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, FormsModule, DatePipe],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  protected readonly title = signal('ClaimTrack');

  // Portal navigation
  currentPortal: 'home' | 'claimant' | 'staff' = 'home';
  claimantPage: 'home' | 'submit' | 'track' = 'home';

  // Page controls
  showClaimForm = false;
  showTrackForm = false;
  showStaffDashboard = false;

  // Claim submission form
  claimForm = {
    claimantName: '',
    claimantEmail: '',
    incidentDescription: '',
    incidentDate: '',
    market: '',
    claimedAmount: 0,
    currencyCode: ''
  };

  // Claim tracking form
  trackingForm = {
    claimNumber: '',
    email: ''
  };

  trackingResult: any = null;
  trackingError = '';

  // Staff dashboard data
  claims: any[] = [];
  officers: any[] = [];
  workload: any[] = [];
  liability: any = null;

  // Additional information data
  additionalInfoMessages: { [claimId: number]: string } = {};
  additionalInfoRequests: any[] = [];
  claimantResponses: { [requestId: number]: string } = {};

  // Staff additional information history
  staffInformationRequests: { [claimId: number]: any[] } = {};
  expandedClaimId: number | null = null;

  constructor(private claimService: ClaimService) {}

  ngOnInit() {
    // Dashboard data loads when the staff portal is opened.
  }

  // Portal navigation functions

  goHome() {
    this.currentPortal = 'home';
    this.claimantPage = 'home';
    this.showClaimForm = false;
    this.showTrackForm = false;
    this.showStaffDashboard = false;
    this.expandedClaimId = null;
  }

  openClaimantPortal() {
    this.currentPortal = 'claimant';
    this.claimantPage = 'home';
    this.showClaimForm = false;
    this.showTrackForm = false;
    this.showStaffDashboard = false;
  }

  openStaffPortal() {
    this.currentPortal = 'staff';
    this.showStaffDashboard = true;
    this.showClaimForm = false;
    this.showTrackForm = false;
    this.expandedClaimId = null;
    this.loadStaffDashboard();
  }

  openClaimSubmission() {
    this.claimantPage = 'submit';
    this.showClaimForm = true;
    this.showTrackForm = false;
  }

  openClaimTracking() {
    this.claimantPage = 'track';
    this.showTrackForm = true;
    this.showClaimForm = false;
    this.trackingResult = null;
    this.trackingError = '';
    this.additionalInfoRequests = [];
  }

  // Claimant functions

  submitClaim() {
    this.claimService.createClaim(this.claimForm).subscribe({
      next: (response) => {
        alert(
          'Claim submitted successfully! Claim Number: ' +
          response.claimNumber
        );

        this.claimForm = {
          claimantName: '',
          claimantEmail: '',
          incidentDescription: '',
          incidentDate: '',
          market: '',
          claimedAmount: 0,
          currencyCode: ''
        };

        this.claimantPage = 'home';
        this.showClaimForm = false;
      },
      error: (error) => {
        console.error('Error submitting claim:', error);
        alert('Unable to submit claim. Please try again.');
      }
    });
  }

  trackClaim() {
    this.trackingResult = null;
    this.trackingError = '';
    this.additionalInfoRequests = [];

    this.claimService.trackClaim(
      this.trackingForm.claimNumber,
      this.trackingForm.email
    ).subscribe({
      next: (response) => {
        this.trackingResult = response;

        if (response.claimId) {
          this.loadAdditionalInformationRequests(response.claimId);
        }
      },
      error: (error) => {
        console.error('Error tracking claim:', error);
        this.trackingError =
          'Claim not found. Please check your claim number and email address.';
      }
    });
  }

  // Staff dashboard functions

  loadStaffDashboard() {
    this.loadClaims();
    this.loadOfficers();
    this.loadWorkload();
    this.loadLiability();
  }

  loadClaims() {
    this.claimService.getClaims().subscribe({
      next: (data) => {
        this.claims = data;
      },
      error: (error) => {
        console.error('Unable to load claims:', error);
      }
    });
  }

  loadOfficers() {
    this.claimService.getOfficers().subscribe({
      next: (data) => {
        this.officers = data;
      },
      error: (error) => {
        console.error('Unable to load officers:', error);
      }
    });
  }

  loadWorkload() {
    this.claimService.getWorkload().subscribe({
      next: (data) => {
        this.workload = data;
      },
      error: (error) => {
        console.error('Unable to load workload:', error);
      }
    });
  }

  loadLiability() {
    this.claimService.getLiability().subscribe({
      next: (data) => {
        this.liability = data;
      },
      error: (error) => {
        console.error('Unable to load liability:', error);
      }
    });
  }

  assignClaim(claimId: number, officerId: number) {
    this.claimService.assignClaim(claimId, officerId).subscribe({
      next: () => {
        alert('Claim assigned successfully!');
        this.loadStaffDashboard();
      },
      error: (error) => {
        console.error('Unable to assign claim:', error);
        alert(error.error || 'Unable to assign claim.');
      }
    });
  }

  updateStatus(claimId: number, status: string) {
    this.claimService.updateClaimStatus(claimId, status).subscribe({
      next: () => {
        alert('Claim status updated successfully!');
        this.loadStaffDashboard();
      },
      error: (error) => {
        console.error('Unable to update claim status:', error);
        alert(error.error || 'Unable to update claim status.');
      }
    });
  }

  getOutstandingClaimsCount(): number {
    return this.claims.filter(
      claim => claim.status !== 'Settled' &&
               claim.status !== 'Rejected'
    ).length;
  }

  getActiveOfficerCount(): number {
    return this.officers.filter(
      officer => officer.isActive
    ).length;
  }

  getUnassignedClaimsCount(): number {
    return this.claims.filter(
      claim => claim.assignedOfficerId == null
    ).length;
  }

  // Additional information functions

  requestAdditionalInformation(claimId: number, officerId: number) {
    const message = this.additionalInfoMessages[claimId];

    if (!message || !message.trim()) {
      alert('Please enter the additional information you need.');
      return;
    }

    this.claimService.requestAdditionalInformation(
      claimId,
      officerId,
      message
    ).subscribe({
      next: () => {
        alert('Additional information request sent successfully!');
        this.additionalInfoMessages[claimId] = '';
        this.loadStaffDashboard();
      },
      error: (error) => {
        console.error('Unable to send information request:', error);
        alert(error.error || 'Unable to send information request.');
      }
    });
  }

  loadAdditionalInformationRequests(claimId: number) {
    this.claimService.getAdditionalInformationRequests(claimId).subscribe({
      next: (data) => {
        this.additionalInfoRequests = data;
      },
      error: (error) => {
        console.error('Unable to load information requests:', error);
      }
    });
  }

  // Load and display request history for claims staff

  loadStaffInformationRequests(claimId: number) {
    if (this.expandedClaimId === claimId) {
      this.expandedClaimId = null;
      return;
    }

    this.expandedClaimId = claimId;

    this.claimService.getAdditionalInformationRequests(claimId).subscribe({
      next: (data) => {
        this.staffInformationRequests[claimId] = data;
      },
      error: (error) => {
        console.error(
          'Unable to load additional information requests:',
          error
        );

        alert('Unable to load additional information requests.');
      }
    });
  }

  submitAdditionalInformationResponse(requestId: number) {
    const response = this.claimantResponses[requestId];

    if (!response || !response.trim()) {
      alert('Please enter your response.');
      return;
    }

    this.claimService.submitAdditionalInformationResponse(
      requestId,
      response
    ).subscribe({
      next: () => {
        alert('Your additional information has been submitted successfully!');

        this.claimantResponses[requestId] = '';

        if (this.trackingResult?.claimId) {
          this.loadAdditionalInformationRequests(
            this.trackingResult.claimId
          );
        }
      },
      error: (error) => {
        console.error('Unable to submit your response:', error);
        alert(error.error || 'Unable to submit your response.');
      }
    });
  }
}