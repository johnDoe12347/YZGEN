@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row">
        {{-- Left Menu --}}
        @include('layouts.left-menu')
        {{-- Main Content --}}
        <div class="col-12 col-md-10 mt-3">
            @if (session('success'))
                <div class="alert alert-success alert-dismissible fade show" role="alert">
                    {{ session('success') }}
                    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                </div>
            @endif
            <div class="d-flex justify-content-between align-item-center">
                <p class="fw-bold" style="font-size: 20px;">
                    @lang('localizationkeys.UserList') (
                    {{ \App\Helpers\NumberHelper::formatByLocale($users->total()) }}
                    @lang('localizationkeys.UserTotal'))
                </p>
                @canWrite
                <div>
                    <a href="{{ route('users.create') }}" class="btn btn-primary btn-sm">
                        @lang('localizationkeys.AddNew')
                    </a>
                </div>
                @endcanWrite
            </div>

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
                                <th>@lang('localizationkeys.RegionStates')</th>
                                <th>@lang('localizationkeys.Distinct')</th>
                                <th>@lang('localizationkeys.Township')</th>
                                <th>@lang('localizationkeys.Role')</th>
                                <th>@lang('localizationkeys.Actions')</th>
                            </tr>
                        </thead>
                        <tbody>
                            @forelse($users as $index => $user)
                            <tr>
                                <td style="text-align: right">
                                    {{ app()->getLocale() == 'mm'
                                    ? \App\Helpers\NumberHelper::ConvertNoEngToMm($users->firstItem() + $index)
                                    : ($users->firstItem() + $index) }}
                                </td>

                                <td>
                                    @canWrite
                                    <a href="{{ route('users.resetpwd.edit', $user->id) }}" style="text-decoration: none;">
                                        {{ $user->first_name }}
                                    </a>
                                    @endcanWrite
                                    @canRead
                                    {{ $user->first_name }}
                                    @endcanRead
                                </td>
                                <td>{{ $user->email ?? '-'}}</td>
                                <td>{{ $user->username }}</td>
                                <td>{{ $user->phone ?? '-'}}</td>
                                <td>{{ $user->regions->region_state_name ?? '-' }}</td>
                                <td>{{ $user->distinct->distinct_name ?? '-' }}</td>
                                <td>{{ $user->townships->township_name ?? '-' }}</td>
                                <td>{{ $user->role }}</td>
                                @canWrite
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
                                @endcanWrite
                            </tr>
                            @empty
                            <tr>
                                <td colspan="11" class="text-center">{{ __('No Users Found') }}</td>
                            </tr>
                            @endforelse
                        </tbody>
                    </table>
                </div>

                <div
                    class="d-flex mx-3 flex-wrap justify-content-md-between justify-content-center align-items-center py-2">

                    <div>
                        {{ $users->appends(request()->query())->links() }}
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
@endsection