@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="d-flex justify-content-between align-items-center mt-3">
                    <h4 class="fw-bold my-3">@lang('localizationkeys.MenuPermission')</h4>
                    <div class="d-flex gap-2">

                        {{-- Save --}}
                        <button type="submit" form="permission-form" class="btn btn-outline-primary normal-btn btn-sm"
                            onclick="return confirm('Are you sure to save permissions?')">
                            @lang('localizationkeys.Save')
                        </button>

                        {{-- Delete (temporally hidden, will be shown only for Admin) --}}
                        {{--
                        @if(auth()->user() && auth()->user()->role === 'Admin')
                            <form id="delete-form" method="POST" action="{{ route('menu-permissions.delete') }}">
                                @csrf
                                <button type="submit" id="delete-button" class="btn btn-outline-danger btn-sm normal-btn" hidden
                                    onclick="return confirm('Are you sure you want to delete selected menus?')">
                                    @lang('localizationkeys.Delete')
                                </button>
                            </form>
                        @endif
                        --}}
                    </div>
                </div>
                @include('session-messages')

                <div class="mb-2 mt-2 bg-white-10 p-4" style="border-radius: 10px">
                    {{-- Permission Form --}}
                    <form id="permission-form" method="POST" action="{{ route('menu-permissions.store') }}">
                        @csrf
                        <table class="table table-bordered">
                            <thead class="table-light">
                                <tr>
                                    {{-- @if(auth()->user() && auth()->user()->role === 'Admin')
                                        <th><input type="checkbox" id="select-all" /></th>
                                    @endif --}}
                                    <th>#</th>
                                    <th>@lang('localizationkeys.Menu')</th>
                                    {{-- <th>@lang('localizationkeys.MenuFor')</th> --}}
                                    @foreach ($roles as $role)
                                        <th>{{ $role }}</th>
                                    @endforeach
                                </tr>
                            </thead>
                            <tbody>
                                @foreach($menus as $index => $menu)
                                    <tr>
                                        {{-- @if(auth()->user() && auth()->user()->role === 'Admin')
                                            <td>
                                                <input type="checkbox" name="delete_menus[]" value="{{ $menu->id }}"
                                                    class="delete-checkbox" form="delete-form">
                                            </td>
                                        @endif --}}
                                        <td>{{ $index + 1 }}</td>
                                        <td>{{ $menu->menu_name }}</td>
                                        {{-- <td>{{ $menu->menu_for ? $menu->menu_for : '-' }}</td> --}}
                                        @foreach($roles as $role)
                                            @php
                                                $perm = $menu->permissions->firstWhere('role_name', $role);
                                            @endphp
                                            <td>
                                                <select name="permissions[{{ $menu->id }}][{{ $role }}]" class="form-select">
                                                    <option value="" {{ !$perm ? 'selected' : '' }}>NA</option>
                                                    <option value="R" {{ $perm && $perm->access_level == 'R' ? 'selected' : '' }}>
                                                        @lang('localizationkeys.ViewOnly')
                                                    </option>
                                                    <option value="RW" {{ $perm && $perm->access_level == 'RW' ? 'selected' : '' }}>
                                                        @lang('localizationkeys.ReadWrite')
                                                    </option>
                                                    <option value="D" {{ $perm && $perm->access_level == 'D' ? 'selected' : '' }}>
                                                        @lang('localizationkeys.Denied')
                                                    </option>
                                                </select>
                                            </td>
                                        @endforeach
                                    </tr>
                                @endforeach
                            </tbody>
                        </table>
                        {{$menus->links()}}
                    </form>
                </div>
            </div>
        </div>
    </div>

    {{-- Select All Checkbox Script --}}
    <script>
        const selectAll = document.getElementById('select-all');
        const checkboxes = document.querySelectorAll('.delete-checkbox');
        const deleteBtn = document.getElementById('delete-button');

        // Function to update delete button
        function updateDeleteButton() {
            const anyChecked = Array.from(checkboxes).some(cb => cb.checked);
            deleteBtn.hidden = !anyChecked;
        }

        // Select All
        selectAll.addEventListener('change', function () {
            const checked = this.checked;
            checkboxes.forEach(cb => cb.checked = checked);
            updateDeleteButton();
        });

        // Individual checkboxes
        checkboxes.forEach(cb => {
            cb.addEventListener('change', updateDeleteButton);
        });
    </script>
@endsection