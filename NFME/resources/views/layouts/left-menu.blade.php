<style>
    .arrow {
        transition: transform 0.3s ease;
    }

    .arrow.rotate {
        transform: rotate(90deg);
    }

    .nav-link.active {
        color: #0d6efd !important;
        font-weight: 600;
    }

    .offcanvas-top {
        height: 100vh;
        /* full screen for top menu */
    }

    .offcanvas-body {
        overflow-y: auto;
        /* scroll if menu is long */
    }
</style>

<!-- Desktop sidebar -->
<div class="d-none d-lg-block col-lg-2 border-rt-6 px-0">
    <div class="d-flex flex-column align-items-start align-items-lg-center min-vh-100 bg-white-10"
        style="font-size: 14px">
        <ul class="nav flex-column w-100 pt-2">
            @foreach($menus->where('parent_id', null) as $menu)
                @php $perm = $menu->permissions->first(); @endphp
                @if(!$perm || $perm->access_level == 'D') @continue @endif

                @if($menu->children->count() > 0)
                    @php $isActiveParent = in_array(Route::currentRouteName(), $menu->children->pluck('route_url')->toArray()); @endphp
                    <li class="nav-item">
                        <a href="#menu-{{ $menu->id }}" data-bs-toggle="collapse"
                            class="nav-link d-flex justify-content-between align-items-center {{ $isActiveParent ? 'active' : '' }}">
                            <span><img src="{{ asset('public/menuIcon/' . $menu->icon_class_name) }}" class="me-1" alt="">@lang('localizationkeys.' . $menu->menu_name)</span>
                            <i class="bi bi-chevron-right arrow {{ $isActiveParent ? 'rotate' : '' }}"></i>
                        </a>
                        <ul class="nav collapse ms-3 {{ $isActiveParent ? 'show' : '' }}" id="menu-{{ $menu->id }}">
                            @foreach($menu->children as $child)
                                @php $childPerm = $child->permissions->first(); @endphp
                                @if(!$childPerm || $childPerm->access_level == 'D') @continue @endif
                                <li class="nav-item w-100">
                                    @if(Route::has($child->route_url))
                                        <a class="nav-link {{ request()->routeIs($child->route_url) ? 'active' : '' }}"
                                            href="{{ Auth::user()->role === 'Student' ? route($child->route_url, ['id' => Auth::user()->id]) : route($child->route_url) }}">
                                            <img src="{{ asset('public/menuIcon/' . $child->icon_class_name) }}" alt="">
                                            {{-- <i class="bi {{$child->icon_class_name}} me-2"></i> --}}
                                            @lang('localizationkeys.' . $child->menu_name)
                                        </a>
                                    @else
                                        <a class="nav-link" href="#">
                                            {{-- <i class="bi {{ $child->icon_class_name }} me-2"></i> --}}
                                            <img src="{{ asset('public/menuIcon/' . $child->icon_class_name) }}" alt="">
                                            @lang("localizationkeys.$child->menu_name")
                                        </a>
                                    @endif
                                </li>
                            @endforeach
                        </ul>
                    </li>
                @else
                    <li class="nav-item">
                        @if(Route::has($menu->route_url))
                        @php
                            $routeUrl=null;
                            $userId=Auth::user()->id;
                            $role=Auth::user()->role;
                            if($menu->menu_name=='Dashboard'){
                                if ($role === 'Admin' ||  $role === 'Staff' ||  $role === 'HeadOffice') {
                                $routeUrl='dashboard';
                                }
                                elseif($role === 'TownshipUserRole'){
                                $routeUrl='townshipDashboard';
                                }
                            }//end dashboard conditions
                            else{
                                $routeUrl=$menu->route_url;
                            }
                             @endphp
                           <a class="nav-link {{ request()->routeIs($menu->route_url) ? 'active' : '' }}"
                            href="{{ route($routeUrl) }}">
                                <img src="{{ asset('public/menuIcon/' . $menu->icon_class_name) }}" alt="">
                                @lang('localizationkeys.' . $menu->menu_name)
                            </a>
                        @else
                            <a class="nav-link" href="#"><i class="bi {{$menu->icon_class_name}} me-2"></i>@lang('localizationkeys.' . $menu->menu_name)</a>
                        @endif
                    </li>
                @endif
            @endforeach
        </ul>
    </div>
</div>

<!-- Tablet & Mobile sidebar (offcanvas top) -->
<div class="offcanvas offcanvas-top d-lg-none" tabindex="-1" id="leftMenu" aria-labelledby="leftMenuLabel">
    <div class="offcanvas-header">
        <h5 class="offcanvas-title" id="leftMenuLabel">@lang('localizationkeys.Menu')</h5>
        <button type="button" class="btn-close text-reset" data-bs-dismiss="offcanvas"></button>
    </div>
    <div class="offcanvas-body">
        <ul class="nav flex-column w-100 pt-2">
            @foreach($menus->where('parent_id', null) as $menu)
                @php $perm = $menu->permissions->first(); @endphp
                @if(!$perm || $perm->access_level == 'D') @continue @endif

                @if($menu->children->count() > 0)
                    @php $isActiveParent = in_array(Route::currentRouteName(), $menu->children->pluck('route_url')->toArray()); @endphp
                    <li class="nav-item">
                        <a href="#menu-{{ $menu->id }}-off" data-bs-toggle="collapse"
                            class="nav-link d-flex justify-content-between align-items-center {{ $isActiveParent ? 'active' : '' }}">
                            <span><i
                                    class="bi {{$menu->icon_class_name}} me-2"></i>@lang('localizationkeys.' . $menu->menu_name)</span>
                            <i class="bi bi-chevron-down arrow {{ $isActiveParent ? 'rotate' : '' }}"></i>
                        </a>
                        <ul class="nav collapse ms-3 {{ $isActiveParent ? 'show' : '' }}" id="menu-{{ $menu->id }}-off">
                            @foreach($menu->children as $child)
                                @php $childPerm = $child->permissions->first(); @endphp
                                @if(!$childPerm || $childPerm->access_level == 'D') @continue @endif
                                <li class="nav-item w-100">
                                    @if(Route::has($child->route_url))
                                        <a class="nav-link {{ request()->routeIs($child->route_url) ? 'active' : '' }}"
                                            href="{{ Auth::user()->role === 'Student' ? route($child->route_url, ['id' => Auth::user()->id]) : route($child->route_url) }}">
                                            <i class="bi {{$child->icon_class_name}} me-2"></i>
                                            @lang('localizationkeys.' . $child->menu_name)
                                        </a>
                                    @else
                                        <a class="nav-link" href="#"><i
                                                class="bi {{$child->icon_class_name}} me-2"></i>@lang('localizationkeys.' . $child->menu_name)</a>
                                    @endif
                                </li>
                            @endforeach
                        </ul>
                    </li>
                @else
                    <li class="nav-item">
                        @if(Route::has($menu->route_url))
                            <a class="nav-link {{ request()->routeIs($menu->route_url) ? 'active' : '' }}"
                                href="{{ route($menu->route_url) }}">
                                <i class="bi {{$menu->icon_class_name}} me-2"></i>
                                @lang('localizationkeys.' . $menu->menu_name)
                            </a>
                        @else
                            <a class="nav-link" href="#"><i
                                    class="bi {{$menu->icon_class_name}} me-2"></i>@lang('localizationkeys.' . $menu->menu_name)</a>
                        @endif
                    </li>
                @endif
            @endforeach
            <!-- User Section -->
<li class="nav-item">
    <a class="nav-link" 
       data-bs-toggle="collapse" 
       href="#userMenu" 
       role="button" 
       aria-expanded="false" 
       aria-controls="userMenu">

        {{-- <span class="badge bg-light text-dark"> --}}
            Setting
        {{-- </span> --}}
        {{-- {{ Auth::user()->last_name }} --}}
        
        <i class="bi bi-chevron-down ms-1"></i>
    </a>

    <div class="collapse" id="userMenu">
        <div class="card card-body border-0 py-2">
            <a class="dropdown-item px-0" href="{{ route('password.edit') }}">
                <i class="bi bi-key me-2"></i> Change Password
            </a>
            <a class="dropdown-item px-0"
               href="{{ route('logout') }}"
               onclick="return confirm('Are you sure to logout?')">
                <i class="bi bi-door-open me-2"></i> Logout
            </a>
        </div>
    </div>
</li>

<!-- Language Section -->
<li class="nav-item mt-2">
    <a class="nav-link" 
       data-bs-toggle="collapse" 
       href="#languageMenu" 
       role="button" 
       aria-expanded="false" 
       aria-controls="languageMenu">

        @switch(app()->getLocale())
            @case('en') English @break
            @case('mm') မြန်မာ @break
            @default Language
        @endswitch

        <i class="bi bi-chevron-down ms-1"></i>
    </a>

    <div class="collapse" id="languageMenu">
        <div class="card card-body border-0 py-2" style="width: 200px">
            <a class="dropdown-item px-0 @if(app()->getLocale() === 'en') active @endif"
               href="{{ route('locale.set', 'en') }}">
                English
            </a>
            <a class="dropdown-item px-0 @if(app()->getLocale() === 'mm') active @endif"
               href="{{ route('locale.set', 'mm') }}">
                မြန်မာ
            </a>
        </div>
    </div>
</li>
        </ul>
    </div>
</div>

<!-- Navbar toggler -->
<button class="navbar-toggler d-lg-none" type="button" data-bs-toggle="offcanvas" data-bs-target="#leftMenu"
    aria-controls="leftMenu">
    <span class="navbar-toggler-icon"></span>
</button>

<script>
    document.addEventListener("DOMContentLoaded", function () {
        const collapseElements = document.querySelectorAll(".collapse");
        collapseElements.forEach(el => {
            el.addEventListener("show.bs.collapse", function () {
                const trigger = document.querySelector(`a[href="#${el.id}"]`);
                const arrow = trigger.querySelector(".arrow");
                if (arrow) arrow.classList.add("rotate");
            });
            el.addEventListener("hide.bs.collapse", function () {
                const trigger = document.querySelector(`a[href="#${el.id}"]`);
                const arrow = trigger.querySelector(".arrow");
                if (arrow) arrow.classList.remove("rotate");
            });
        });
    });
</script>