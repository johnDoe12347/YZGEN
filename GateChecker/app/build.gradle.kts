val appFlavorName = "gatechecker-app-flavour"

plugins {
    id("com.android.application")
}

android {
    namespace = "cts.android.gatechecker"
    compileSdk = 33

    defaultConfig {
        applicationId = "cts.android"
        minSdk = 28
        targetSdk = 33
        versionCode = 23
        versionName = "0.0.0.23"

        testInstrumentationRunner = "androidx.test.runner.AndroidJUnitRunner"
    }

    buildFeatures {
        buildConfig = true
    }

    buildTypes {
        release {
            isMinifyEnabled = true
            proguardFiles(
                getDefaultProguardFile("proguard-android-optimize.txt"),
                "proguard-rules.pro"
            )
        }
    }

    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_17
        targetCompatibility = JavaVersion.VERSION_17
    }

    flavorDimensions.add(appFlavorName)

    productFlavors {
        val ftpPackageKeyName = "GC_FTP_PACKAGE";
        val appName = "app_name";
        val gateChecker = "GateChecker"
        val gateChecker2 = "GateChecker2"
        val gateChecker3 = "GateChecker3"
        val appFolderName = "GC_FOLDER";

        create(gateChecker) {
            dimension = appFlavorName
            applicationIdSuffix = ".gatechecker"
            buildConfigField("String", ftpPackageKeyName, "\"cts.android.gatecheckerftp\"")
            buildConfigField("String", appFolderName, "\"gatechecker\"")
            resValue("string", appName, gateChecker)
        }

        create(gateChecker2) {
            dimension = appFlavorName
            applicationIdSuffix = ".gatechecker2"
            buildConfigField("String", ftpPackageKeyName, "\"cts.android.gatecheckerftp2\"")
            buildConfigField("String", appFolderName, "\"gatechecker2\"")
            resValue("string", appName, gateChecker2)
        }

        create(gateChecker3) {
            dimension = appFlavorName
            applicationIdSuffix = ".gatechecker3"
            buildConfigField("String", ftpPackageKeyName, "\"cts.android.gatecheckerftp3\"")
            buildConfigField("String", appFolderName, "\"gatechecker3\"")
            resValue("string", appName, gateChecker3)
        }
    }

    applicationVariants.all {
        this.outputs
            .map { it as com.android.build.gradle.internal.api.ApkVariantOutputImpl }
            .forEach { output ->
                var apkName = "CTS${this.flavorName}.apk"
                output.outputFileName = apkName
            }
    }
}

dependencies {
    implementation("androidx.appcompat:appcompat:1.6.1")
    implementation("com.google.android.material:material:1.6.1")
    implementation("androidx.constraintlayout:constraintlayout:2.1.4")
    implementation("com.google.code.gson:gson:2.10.1")
    implementation("androidx.activity:activity:1.6.1")
    testImplementation("junit:junit:4.13.2")
    androidTestImplementation("androidx.test.ext:junit:1.1.5")
    androidTestImplementation("androidx.test.espresso:espresso-core:3.5.1")
}