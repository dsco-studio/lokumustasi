// Game Center girisi ve kimlik dogrulama imzasi (Unity Authentication: SignInWithAppleGameCenterAsync)
// Sonuc tek satirlik JSON olarak C# tarafina doner: {"ok":true,"id":...,"url":...,"sig":...,"salt":...,"ts":...}
#import <GameKit/GameKit.h>
#import <UIKit/UIKit.h>

extern UIViewController* UnityGetGLViewController();

typedef void (*LUGCCallback)(const char* json);
static LUGCCallback luGcCallback = NULL;

static void LUGCSend(NSDictionary* d)
{
    LUGCCallback cb = luGcCallback;
    luGcCallback = NULL;   // her istek icin bir kez
    if (cb == NULL) return;
    NSData* data = [NSJSONSerialization dataWithJSONObject:d options:0 error:nil];
    NSString* s = data ? [[NSString alloc] initWithData:data encoding:NSUTF8StringEncoding] : @"{\"ok\":false}";
    cb([s UTF8String]);
}

static void LUGCFetch(GKLocalPlayer* lp)
{
    void (^done)(NSURL*, NSData*, NSData*, uint64_t, NSError*) = ^(NSURL* url, NSData* sig, NSData* salt, uint64_t ts, NSError* e) {
        if (e != nil || url == nil || sig == nil || salt == nil) { LUGCSend(@{ @"ok": @NO }); return; }
        LUGCSend(@{
            @"ok": @YES,
            @"id": lp.teamPlayerID ?: @"",
            @"url": url.absoluteString ?: @"",
            @"sig": [sig base64EncodedStringWithOptions:0],
            @"salt": [salt base64EncodedStringWithOptions:0],
            @"ts": [NSString stringWithFormat:@"%llu", ts]
        });
    };
    if (@available(iOS 13.5, *)) [lp fetchItemsForIdentityVerificationSignature:done];
    else LUGCSend(@{ @"ok": @NO });
}

extern "C" void LU_GCAuth(LUGCCallback cb)
{
    luGcCallback = cb;
    dispatch_async(dispatch_get_main_queue(), ^{
        GKLocalPlayer* lp = [GKLocalPlayer localPlayer];
        if (lp.isAuthenticated) { LUGCFetch(lp); return; }
        lp.authenticateHandler = ^(UIViewController* vc, NSError* err) {
            if (vc != nil)
            {
                UIViewController* root = UnityGetGLViewController();
                if (root != nil) [root presentViewController:vc animated:YES completion:nil];
                return;
            }
            if (lp.isAuthenticated) LUGCFetch(lp);
            else LUGCSend(@{ @"ok": @NO });
        };
    });
}
