// Lokum Ustasi: Apple App Tracking Transparency (ATT) izni.
// Normalde AdMob'un IDFA aciklayici mesaji (UMP) izni sorar; o sormadiysa LUAds.AfterConsent buradan sorar,
// boylece App Store incelemesinde izin penceresi her durumda gorunur.
#import <Foundation/Foundation.h>
#import <AppTrackingTransparency/AppTrackingTransparency.h>

extern "C" {
    // 0 = sorulmadi, 1 = kisitli, 2 = reddedildi, 3 = izin verildi
    int LU_ATTStatus()
    {
        if (@available(iOS 14, *))
            return (int)[ATTrackingManager trackingAuthorizationStatus];
        return 3;
    }

    void LU_ATTRequest()
    {
        if (@available(iOS 14, *))
        {
            dispatch_async(dispatch_get_main_queue(), ^{
                [ATTrackingManager requestTrackingAuthorizationWithCompletionHandler:^(ATTrackingManagerAuthorizationStatus status) {}];
            });
        }
    }
}
