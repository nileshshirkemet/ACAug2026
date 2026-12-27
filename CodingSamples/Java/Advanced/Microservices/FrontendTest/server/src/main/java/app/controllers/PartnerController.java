package app.controllers;

import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import app.controllers.resources.LoginEntry;
import app.support.JwtHelper;
import app.support.OtpHelper;

@RestController
@RequestMapping("/api/partner")
public class PartnerController {
    
    private final OtpHelper otpHelper;

    private final JwtHelper jwtHelper;

    public PartnerController(OtpHelper otpHelper, JwtHelper jwtHelper) {
        this.otpHelper = otpHelper;
        this.jwtHelper = jwtHelper;
    }
    
    @GetMapping("/{id}")
    public ResponseEntity<Void> sendPasscode(@PathVariable String id) {
        otpHelper.mailPasscode(id);
        return ResponseEntity.noContent().build();
    }

    @PostMapping
    public ResponseEntity<String> sendToken(@RequestBody LoginEntry login) {
        if(otpHelper.verifyPasscode(login.partnerId(), login.passcode())){
            String token = jwtHelper.createToken(login.partnerId());
            return ResponseEntity.ok(token);
        }
        return ResponseEntity.status(HttpStatus.UNAUTHORIZED).build();
    }
}
