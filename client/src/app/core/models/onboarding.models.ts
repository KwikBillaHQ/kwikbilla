export interface OnboardingRequest {
  firstName: string;
  lastName: string;
  businessName: string;
  email: string;
  bankCode: string;
  accountNumber: string;
  agreed: boolean;
}

export enum OnboardingStep {
  Start = 'Start',
  PendingVerification = 'PendingVerification',
  Complete = 'Complete',
}

export type SavedDetails = Omit<OnboardingRequest, 'agreed'> & { accountName: string };

export interface OnboardingSession {
  step: OnboardingStep;
  details: SavedDetails | null;
}