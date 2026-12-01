
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ClaimService {

  private apiUrl = 'http://localhost:5201/api/Claim';
  private officerUrl = 'http://localhost:5201/api/ClaimsOfficer';
  private additionalInfoUrl = 'http://localhost:5201/api/AdditionalInformation';

  constructor(private http: HttpClient) {}

  // Claimant functions

  createClaim(claim: any): Observable<any> {
    return this.http.post(this.apiUrl, claim);
  }

  getClaims(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  trackClaim(claimNumber: string, email: string): Observable<any> {
    return this.http.get(
      `${this.apiUrl}/track?claimNumber=${encodeURIComponent(claimNumber)}&email=${encodeURIComponent(email)}`
    );
  }

  // Claims staff functions

  getUnassignedClaims(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/unassigned`);
  }

  getOfficers(): Observable<any[]> {
    return this.http.get<any[]>(this.officerUrl);
  }

  assignClaim(claimId: number, officerId: number): Observable<any> {
    return this.http.put(
      `${this.apiUrl}/${claimId}/assign`,
      { officerId: officerId }
    );
  }

  updateClaimStatus(claimId: number, status: string): Observable<any> {
    return this.http.put(
      `${this.apiUrl}/${claimId}/status`,
      { status: status }
    );
  }

  getWorkload(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/workload`);
  }

  getLiability(): Observable<any> {
    return this.http.get(`${this.apiUrl}/liability`);
  }

  // Additional information functions

  requestAdditionalInformation(
    claimId: number,
    officerId: number,
    requestMessage: string
  ): Observable<any> {
    return this.http.post(this.additionalInfoUrl, {
      claimId: claimId,
      requestedByOfficerId: officerId,
      requestMessage: requestMessage
    });
  }

  getAdditionalInformationRequests(claimId: number): Observable<any[]> {
    return this.http.get<any[]>(
      `${this.additionalInfoUrl}/claim/${claimId}`
    );
  }

  submitAdditionalInformationResponse(
    requestId: number,
    responseMessage: string
  ): Observable<any> {
    return this.http.put(
      `${this.additionalInfoUrl}/${requestId}/response`,
      { responseMessage: responseMessage }
    );
  }
}
