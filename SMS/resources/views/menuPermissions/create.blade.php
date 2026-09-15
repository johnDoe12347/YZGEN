@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <h4 class="my-3">@lang('localizationkeys.MenuPermission')</h4>
                @include('session-messages')

                <div class="mb-2 mt-2 bg-white-10 p-4" style="border-radius: 10px">
                    <form id="filterForm" method="GET" action="{{ route('menu-permissions.create') }}"
                        class="row align-items-center justify-content-end">
                        <div class="col-12 col-md-3 mt-2 mt-md-0">
                            <div class="input-group">
                                <span class="input-group-text bg-white border-end-0">
                                    <i class="fa-solid fa-magnifying-glass" style="color: grey"></i>
                                </span>
                                <input type="text" name="search" id="sectionSearchInput" class="form-control border-start-0"
                                    placeholder="Type and search Menu..." value="{{ request('search') }}">
                            </div>
                        </div>
                    </form>
                    <form method="POST" action="{{ route('menu-permissions.store') }}" class="mt-3">
                        @csrf
                        <div class="table-responsive">
                        <table class="table table-bordered">
                            <thead class="table-light">
                                <tr>
                                    <th>#</th>
                                    <th>@lang('localizationkeys.Menu')</th>
                                    <th>@lang('localizationkeys.MenuFor')</th>
                                    @foreach($roles as $role)
                                        <th>{{ $role }}</th>
                                    @endforeach
                                </tr>
                            </thead>
                            <tbody>
                                @foreach($menus as $index => $menu)
                                    <tr>
                                        <td>{{ $menus->firstItem() + $index }}</td>
                                        <td>{{ $menu->menu_name }}</td>
                                        <td>{{ $menu->menu_for ?: '-' }}</td>
                                        @foreach($roles as $role)
                                            @php
                                                $perm = $menu->permissions->firstWhere('role_name', $role);
                                            @endphp
                                            <td>
                                                <select name="permissions[{{ $menu->id }}][{{ $role }}]" class="form-select">
                                                    <option value="" {{ !$perm ? 'selected' : '' }}>NA</option>
                                                    <option value="R" {{ $perm && $perm->access_level == 'R' ? 'selected' : '' }}>
                                                        @lang('localizationkeys.Read')</option>
                                                    <option value="W" {{ $perm && $perm->access_level == 'W' ? 'selected' : '' }}>
                                                        @lang('localizationkeys.Write')</option>
                                                    <option value="RW" {{ $perm && $perm->access_level == 'RW' ? 'selected' : '' }}>
                                                        @lang('localizationkeys.ReadWrite')</option>
                                                    <option value="D" {{ $perm && $perm->access_level == 'D' ? 'selected' : '' }}>
                                                        @lang('localizationkeys.Denied')</option>
                                                </select>
                                            </td>
                                        @endforeach
                                    </tr>
                                @endforeach
                            </tbody>
                        </table>
                        </div>
                        <div class="d-flex justify-content-start">
                            {{ $menus->appends(['search' => request('search')])->links() }}
                        </div>

                        <button type="submit" class="btn btn-outline-primary mt-3"
                            onclick="return confirm('Are you sure to save permissions?')">
                             @lang('localizationkeys.Save')
                        </button>
                    </form>
                </div>
            </div>
        </div>
    </div>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const searchInput = document.getElementById('sectionSearchInput');
            let debounceTimer;

            searchInput.addEventListener('keyup', function (e) {
                clearTimeout(debounceTimer);
                if (e.key === 'Enter') {
                    this.form.submit();
                }
            });
            // Focus on input after page reload
        if (searchInput.value) {
            searchInput.focus();
            // Move cursor to the end
            const val = searchInput.value;
            searchInput.value = '';
            searchInput.value = val;
        }
        });
    </script>
@endsection