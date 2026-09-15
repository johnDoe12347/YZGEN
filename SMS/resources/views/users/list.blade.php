@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            {{-- Left Menu --}}
            @include('layouts.left-menu')
            {{-- Main Content --}}
            <div class="col-12 col-md-10 mt-3">
                <div class="d-flex justify-content-between align-item-center">
                    <p class="fw-bold" style="font-size: 20px;">
                        @lang('localizationkeys.UserList')
                    </p>
                    <div>
                        <a href="{{ route('users.create') }}" class="btn btn-primary btn-sm">
                            @lang('localizationkeys.AddNew')
                        </a>
                    </div>
                </div>
                @if (session('success'))
                    <div class="alert alert-success alert-dismissible fade show" role="alert">
                        {{ session('success') }}
                        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                    </div>
                @endif

                <div class="card">
                    <div class="card-body table-responsive">
                        <table class="table table-bordered">
                            <thead style="font-size:14px; background-color: #dbeafe;">
                                <tr>
                                    <th>@lang('localizationkeys.No')</th>
                                    <th>@lang('localizationkeys.Name')</th>
                                    <th>@lang('localizationkeys.Email')</th>
                                    <th>@lang('localizationkeys.UserName')</th>
                                    <th>@lang('localizationkeys.PhoneNumber')</th>
                                    <th>@lang('localizationkeys.Role')</th>
                                    <th>@lang('localizationkeys.Actions')</th>
                                </tr>
                            </thead>
                            <tbody>
                                @forelse($users as $index => $user)
                                    <tr>
                                        <th scope="row">{{ $users->firstItem() + $index }}</th>
                                        <td>
                                            <a href="{{ route('users.resetpwd.edit', $user->id) }}" class="text-decoration-none"
                                                style="color:black; cursor: pointer;">
                                                {{ $user->first_name }}
                                            </a>
                                        </td>
                                        <td>{{ $user->email ?? '-'}}</td>
                                        <td>{{ $user->username }}</td>
                                        <td>{{ $user->phone ?? '-'}}</td>
                                        <td>{{ $user->role }}</td>
                                        <td class="text-center">
                                            <a href="{{ route('users.edit', $user->id) }}"
                                                class="btn btn-sm btn-outline-primary action-btn">
                                                @lang('localizationkeys.Edit')
                                            </a>
                                            {{-- <a href="{{ route('users.resetpwd.edit', $user->id) }}"
                                                class="btn btn-sm btn-secondary mb-1">
                                                @lang('localizationkeys.ResetPassword')
                                            </a> --}}
                                            <form action="{{ route('users.destroy', $user->id) }}" method="POST"
                                                class="d-inline-block" onsubmit="return confirm('Are you sure?');">
                                                @csrf
                                                @method('DELETE')
                                                <button class="btn btn-sm btn-outline-danger action-btn">
                                                    @lang('localizationkeys.Delete')
                                                </button>
                                            </form>
                                        </td>
                                    </tr>
                                @empty
                                    <tr>
                                        <td colspan="11" class="text-center">{{ __('No Users Found') }}</td>
                                    </tr>
                                @endforelse
                            </tbody>
                        </table>
                    </div>

                    @if ($users->count() > 0)
                                <div class="d-flex mx-3 flex-wrap justify-content-md-between justify-content-center align-items-center">

                                    <p class="fw-bold mb-0">
                                        @lang('localizationkeys.Total'):
                                        <span class="text">
                                            {{ $users->total() }}
                                        </span>
                                        @lang('localizationkeys.Users')
                                    </p>

                                    {{ $users->appends(request()->query())->links() }}

                                </div>
                                @endif
                </div>
            </div>
        </div>
    </div>
@endsection