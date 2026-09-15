@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-4">
                <div class="card shadow-sm rounded-4">
                    <div class="card-header bg-seconary rounded-top-4">
                        <h4 class="mb-0">@lang('localizationkeys.AddRole')</h4>
                    </div>

                    {{-- Success message --}}
                    @if (session('success'))
                        <div class="alert alert-success mt-3">
                            {{ session('success') }}
                        </div>
                    @endif

                    <div class="card-body px-4 py-3">
                        <form action="{{ route('roles.store') }}" method="POST">
                            @csrf

                            <div class="row">
                                {{-- Role Name --}}
                                <div class="col-md-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.RoleName')</label>
                                    <input type="text" 
                                           name="name" 
                                           class="form-control @error('name') is-invalid @enderror"
                                           placeholder="Enter Role Name"
                                           value="{{ old('name') }}"
                                           required>
                                    @error('name')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>

                                {{-- Guard Name --}}
                                <div class="col-md-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.GuardName')</label>
                                    <input type="text" 
                                           name="guard_name" 
                                           class="form-control @error('guard_name') is-invalid @enderror"
                                           placeholder="web"
                                           value="{{ old('guard_name', 'web') }}"
                                           required>
                                    @error('guard_name')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>

                             <div class="row">
                            <div class="col-md-4 pt-2">
                                                <label class="form-label d-block fw-bold">@lang('localizationkeys.Is SystemAdmin?')</label>
                                                <div class="form-check form-check-inline">
                                                    <input class="form-check-input" style="font-size: 12px"
                                                        type="radio" name="is_system_admin" id="systemAdminYes"
                                                        value="1"
                                                        {{ old('is_system_admin') == '1' ? 'checked' : '' }}>
                                                    <label class="form-check-label"
                                                        for="systemAdminYes">@lang('localizationkeys.YesRdo')</label>
                                                </div>
                                                <div class="form-check form-check-inline">
                                                    <input class="form-check-input" type="radio" name="is_system_admin"
                                                        id="systemAdminNo" value="0"
                                                        {{ old('is_system_admin') == '0' ? 'checked' : '' }}>
                                                    <label class="form-check-label"
                                                        for="systemAdminNo">@lang('localizationkeys.NoRdo')</label>
                                                </div>
                                                </div>

                            {{-- Buttons --}}
                            <div class="d-flex justify-content-start mt-4">
                                <button type="submit" class="btn btn-outline-primary">
                                    @lang('localizationkeys.Save')
                                </button>

                                <a href="{{ route('roles.index') }}" class="ms-2 btn btn-outline-danger">
                                   @lang('localizationkeys.Cancel')
                                </a>
                            </div>
                        </form>
                    </div>
                </div>
            </div>

        </div>
    </div>
@endsection
