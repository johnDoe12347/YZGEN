<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\App;
use Illuminate\Support\Facades\Session;

class LocaleController extends Controller
{
    public function setLocale(Request $request, $lang)
    {
        if (!in_array($lang, ['en', 'mm'])) {
            abort(400);
        }

        // Save selected language to session
        Session::put('locale', $lang);
        App::setLocale($lang);

        // Determine the redirect URL
        $redirectTo = $request->headers->get('referer'); // previous page

        if (!$redirectTo || str_contains($redirectTo, '/locale/')) {
            // fallback to login page if previous URL is invalid or /locale/*
            $redirectTo = route('login');
        }

        return redirect()->to($redirectTo);
    }
}
